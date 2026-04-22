<?php
// RESIS Order Controller
// api/controllers/OrderController.php

class OrderController 
{
    private $db;
    
    public function __construct() 
    {
        AuthController::requireAuth();
        $this->db = Database::getInstance()->getConnection();
    }
    
    public function createOrder($input) 
    {
        try {
            $tableId = $input['table_id'];
            $items = $input['items'];
            $userId = SessionManager::get('user_id');
            
            if (empty($items)) {
                ApiResponse::error('Sipariş listesi boş');
            }
            
            $this->db->beginTransaction();
            
            // Masa açık mı kontrol et veya aç
            $adisyonNo = $this->ensureTableOpen($tableId, $userId);
            
            foreach ($items as $item) {
                $this->addOrderItem($adisyonNo, $item, $userId);
            }
            
            // Toplam tutarı güncelle
            $this->updateOrderTotal($adisyonNo);
            
            $this->db->commit();
            
            Logger::info("Order created for table $tableId, adisyon: $adisyonNo by user: " . SessionManager::get('username'));
            
            ApiResponse::success([
                'adisyon_no' => $adisyonNo,
                'table_id' => $tableId,
                'items_count' => count($items)
            ], 'Sipariş başarıyla oluşturuldu');
            
        } catch (Exception $e) {
            $this->db->rollBack();
            Logger::error("Error creating order: " . $e->getMessage());
            ApiResponse::error('Sipariş oluşturulurken hata oluştu: ' . $e->getMessage());
        }
    }
    
    public function sendOrder($orderId) 
    {
        try {
            $userId = SessionManager::get('user_id');
            
            // Gönderilecek siparişleri güncelle (durum 0 = gönderilmedi -> 1 = gönderildi)
            $stmt = $this->db->prepare("
                UPDATE sip_temp_tbl 
                SET sip_temp_durum = '1', sip_temp_pda_gonder = '2'
                WHERE sip_temp_adisyon_no = ? AND sip_temp_durum = '0'
            ");
            $stmt->execute([$orderId]);
            
            $affectedRows = $stmt->rowCount();
            
            if ($affectedRows === 0) {
                ApiResponse::error('Gönderilecek sipariş bulunamadı');
            }
            
            Logger::info("Order sent: $orderId by user: " . SessionManager::get('username'));
            
            ApiResponse::success([
                'sent_items' => $affectedRows
            ], 'Sipariş mutfağa gönderildi');
            
        } catch (Exception $e) {
            Logger::error("Error sending order: " . $e->getMessage());
            ApiResponse::error('Sipariş gönderilirken hata oluştu');
        }
    }
    
    public function getOrder($adisyonNo) 
    {
        try {
            // Adisyon bilgileri
            $stmt = $this->db->prepare("
                SELECT 
                    sd.sip_detay_adisyon_no as adisyon_no,
                    sd.sip_detay_masa_id as table_id,
                    m.masa_ad as table_name,
                    sd.sip_detay_kuver_adet as kuver_sayisi,
                    sd.sip_detay_acilis_tarih as start_time,
                    sd.sip_detay_tutar as total_amount,
                    sd.sip_detay_indirim_tutar as discount_amount,
                    k.kullanici_ad as garson_name
                FROM sip_detay_tbl sd
                INNER JOIN masa_tbl m ON sd.sip_detay_masa_id = m.masa_id
                LEFT JOIN kullanici k ON sd.sip_detay_garson_id = k.kullanici_id
                WHERE sd.sip_detay_adisyon_no = ?
            ");
            $stmt->execute([$adisyonNo]);
            $order = $stmt->fetch();
            
            if (!$order) {
                ApiResponse::error('Sipariş bulunamadı');
            }
            
            // Sipariş kalemleri
            $order['items'] = $this->getOrderItems($adisyonNo);
            
            // Ödemeler
            $order['payments'] = $this->getOrderPayments($adisyonNo);
            
            ApiResponse::success($order);
            
        } catch (Exception $e) {
            Logger::error("Error fetching order: " . $e->getMessage());
            ApiResponse::error('Sipariş bilgileri yüklenirken hata oluştu');
        }
    }
    
    public function updateOrderItem($itemId, $input) 
    {
        try {
            $newQuantity = $input['quantity'] ?? null;
            $newPortion = $input['portion'] ?? 1;
            
            if ($newQuantity === null || $newQuantity <= 0) {
                ApiResponse::error('Geçerli bir miktar giriniz');
            }
            
            // Mevcut sipariş kalemini al
            $stmt = $this->db->prepare("
                SELECT 
                    st.sip_temp_id,
                    st.sip_temp_adisyon_no,
                    st.sip_temp_miktar as current_quantity,
                    st.sip_temp_porsiyon_miktar as current_portion,
                    st.sip_temp_tutar as current_total,
                    s.stk_krt_satis_fiyat_1 as unit_price,
                    st.sip_temp_durum
                FROM sip_temp_tbl st
                INNER JOIN stk_krt_tbl s ON st.sip_temp_stk_krt_id = s.stk_krt_id
                WHERE st.sip_temp_id = ?
            ");
            $stmt->execute([$itemId]);
            $item = $stmt->fetch();
            
            if (!$item) {
                ApiResponse::error('Sipariş kalemi bulunamadı');
            }
            
            if ($item['sip_temp_durum'] !== '0' && $item['sip_temp_durum'] !== '3') {
                ApiResponse::error('Gönderilmiş sipariş değiştirilemez');
            }
            
            // Yeni tutarı hesapla
            $newTotal = $item['unit_price'] * $newQuantity * $newPortion;
            $oldTotal = $item['current_total'];
            
            // Sipariş kalemini güncelle
            $stmt = $this->db->prepare("
                UPDATE sip_temp_tbl 
                SET sip_temp_miktar = ?, 
                    sip_temp_porsiyon_miktar = ?, 
                    sip_temp_tutar = ?
                WHERE sip_temp_id = ?
            ");
            $stmt->execute([$newQuantity, $newPortion, $newTotal, $itemId]);
            
            // Ana sipariş tutarını güncelle
            $stmt = $this->db->prepare("
                UPDATE sip_detay_tbl 
                SET sip_detay_tutar = sip_detay_tutar - ? + ?
                WHERE sip_detay_adisyon_no = ?
            ");
            $stmt->execute([$oldTotal, $newTotal, $item['sip_temp_adisyon_no']]);
            
            Logger::info("Order item updated: $itemId by user: " . SessionManager::get('username'));
            
            ApiResponse::success(null, 'Sipariş kalemi güncellendi');
            
        } catch (Exception $e) {
            Logger::error("Error updating order item: " . $e->getMessage());
            ApiResponse::error('Sipariş kalemi güncellenirken hata oluştu');
        }
    }
    
    public function deleteOrderItem($itemId) 
    {
        try {
            // Silinecek kalemi al
            $stmt = $this->db->prepare("
                SELECT 
                    sip_temp_adisyon_no,
                    sip_temp_tutar,
                    sip_temp_durum,
                    sip_temp_stk_krt_id
                FROM sip_temp_tbl 
                WHERE sip_temp_id = ?
            ");
            $stmt->execute([$itemId]);
            $item = $stmt->fetch();
            
            if (!$item) {
                ApiResponse::error('Sipariş kalemi bulunamadı');
            }
            
            if ($item['sip_temp_durum'] !== '0' && $item['sip_temp_durum'] !== '3') {
                // Gönderilmiş siparişi iade olarak işle
                return $this->returnOrderItem($itemId);
            }
            
            // Karışık ürün kontrolü (stk_krt_id = 1)
            if ($item['sip_temp_stk_krt_id'] == '1') {
                // Karışık ürünün alt kalemlerini de sil
                $stmt = $this->db->prepare("
                    DELETE FROM sip_temp_alt_tbl 
                    WHERE sip_temp_alt_ust_id = ?
                ");
                $stmt->execute([$itemId]);
            }
            
            // Ana kalemi sil
            $stmt = $this->db->prepare("
                DELETE FROM sip_temp_tbl WHERE sip_temp_id = ?
            ");
            $stmt->execute([$itemId]);
            
            // Ana sipariş tutarını güncelle
            $stmt = $this->db->prepare("
                UPDATE sip_detay_tbl 
                SET sip_detay_tutar = sip_detay_tutar - ?
                WHERE sip_detay_adisyon_no = ?
            ");
            $stmt->execute([$item['sip_temp_tutar'], $item['sip_temp_adisyon_no']]);
            
            Logger::info("Order item deleted: $itemId by user: " . SessionManager::get('username'));
            
            ApiResponse::success(null, 'Sipariş kalemi silindi');
            
        } catch (Exception $e) {
            Logger::error("Error deleting order item: " . $e->getMessage());
            ApiResponse::error('Sipariş kalemi silinirken hata oluştu');
        }
    }
    
    private function returnOrderItem($itemId) 
    {
        try {
            $userId = SessionManager::get('user_id');
            
            // İade işlemi (mevcut kodunuzdaki iade yapısına göre)
            $stmt = $this->db->prepare("
                SELECT 
                    st.sip_temp_adisyon_no,
                    st.sip_temp_stk_krt_id,
                    st.sip_temp_miktar,
                    st.sip_temp_tutar
                FROM sip_temp_tbl st
                WHERE st.sip_temp_id = ?
            ");
            $stmt->execute([$itemId]);
            $item = $stmt->fetch();
            
            if (!$item) {
                ApiResponse::error('İade edilecek kalem bulunamadı');
            }
            
            // İade tablosuna kayıt
            $stmt = $this->db->prepare("
                INSERT INTO sip_iade_tbl (
                    sip_iade_adisyon_no, sip_iade_stk_krt_id, sip_iade_miktar,
                    sip_iade_tutar, sip_iade_sip_temp_id, sip_iade_ek_kllnc_tnm_id,
                    sip_iade_ek_kayit_zaman, sip_iade_islem_tip
                ) VALUES (?, ?, ?, ?, ?, ?, NOW(), '6')
            ");
            $stmt->execute([
                $item['sip_temp_adisyon_no'],
                $item['sip_temp_stk_krt_id'],
                $item['sip_temp_miktar'],
                $item['sip_temp_tutar'],
                $itemId,
                $userId
            ]);
            
            // Karışık ürün ise alt kalemleri de iade et
            if ($item['sip_temp_stk_krt_id'] == '1') {
                $this->returnMixedProductItems($itemId, $item['sip_temp_adisyon_no'], $userId);
            }
            
            // Orijinal kalemi sil
            $stmt = $this->db->prepare("DELETE FROM sip_temp_tbl WHERE sip_temp_id = ?");
            $stmt->execute([$itemId]);
            
            // Adisyon tutarını güncelle
            $stmt = $this->db->prepare("
                UPDATE sip_detay_tbl 
                SET sip_detay_tutar = sip_detay_tutar - ?
                WHERE sip_detay_adisyon_no = ?
            ");
            $stmt->execute([$item['sip_temp_tutar'], $item['sip_temp_adisyon_no']]);
            
            Logger::info("Order item returned: $itemId by user: " . SessionManager::get('username'));
            
            ApiResponse::success(null, 'Sipariş iade edildi');
            
        } catch (Exception $e) {
            Logger::error("Error returning order item: " . $e->getMessage());
            ApiResponse::error('Sipariş iadesi sırasında hata oluştu');
        }
    }
    
    private function ensureTableOpen($tableId, $userId) 
    {
        // Masa açık mı kontrol et
        $stmt = $this->db->prepare("
            SELECT sip_detay_adisyon_no 
            FROM sip_detay_tbl 
            WHERE sip_detay_masa_id = ? AND sip_detay_masa_durum = '0'
        ");
        $stmt->execute([$tableId]);
        $adisyonNo = $stmt->fetchColumn();
        
        if ($adisyonNo) {
            return $adisyonNo;
        }
        
        // Masa kapalıysa hata ver (frontend'de masa açma işlemi yapılmalı)
        throw new Exception('Masa kapalı. Önce masayı açın.');
    }
    
    private function addOrderItem($adisyonNo, $item, $userId) 
    {
        $productId = $item['productId'];
        $quantity = $item['quantity'];
        $price = $item['price'];
        $totalAmount = $price * $quantity;
        
        // Ürün bilgilerini al
        $stmt = $this->db->prepare("
            SELECT stk_krt_menu, stk_krt_ad 
            FROM stk_krt_tbl 
            WHERE stk_krt_id = ?
        ");
        $stmt->execute([$productId]);
        $product = $stmt->fetch();
        
        // Ana sipariş kalemini ekle
        $stmt = $this->db->prepare("
            INSERT INTO sip_temp_tbl (
                sip_temp_adisyon_no, sip_temp_stk_krt_id, sip_temp_miktar,
                sip_temp_tutar, sip_temp_durum, sip_temp_kat_id,
                sip_temp_alt_id, sip_temp_alt_tip, sip_temp_ek_kllnc_tnm_id,
                sip_temp_ek_kayit_zaman, sip_temp_porsiyon_miktar, sip_temp_sira
            ) VALUES (?, ?, ?, ?, '0', '0', '0', '0', ?, NOW(), '1', '0')
        ");
        
        $stmt->execute([
            $adisyonNo, $productId, $quantity, $totalAmount, $userId
        ]);
        
        $sipTempId = $this->db->lastInsertId();
        
        // Menü ürünü ise menü içeriğini ekle
        if ($product['stk_krt_menu'] == '1') {
            $this->addMenuItems($sipTempId, $productId, $adisyonNo, $userId);
        }
        
        // Zorunlu ek malzemeleri ekle
        $this->addRequiredExtras($sipTempId, $productId, $adisyonNo, $userId);
        
        return $sipTempId;
    }
    
    private function addMenuItems($sipTempId, $menuProductId, $adisyonNo, $userId) 
    {
        $stmt = $this->db->prepare("
            SELECT menu_tnm_icerik_id, menu_tnm_miktar 
            FROM menu_tnm_tbl 
            WHERE menu_tnm_urun_id = ? AND menu_tnm_durum = '1'
        ");
        $stmt->execute([$menuProductId]);
        
        while ($menuItem = $stmt->fetch()) {
            $stmt2 = $this->db->prepare("
                INSERT INTO sip_temp_menu_tbl (
                    sip_temp_menu_urun_id, sip_temp_menu_icerik_id, sip_temp_menu_miktar,
                    sip_temp_menu_sip_temp_id, sip_temp_menu_adisyon_no,
                    sip_temp_menu_ek_kllnc_tnm_id, sip_temp_menu_ek_kayit_zaman
                ) VALUES (?, ?, ?, ?, ?, ?, NOW())
            ");
            $stmt2->execute([
                $menuProductId,
                $menuItem['menu_tnm_icerik_id'],
                $menuItem['menu_tnm_miktar'],
                $sipTempId,
                $adisyonNo,
                $userId
            ]);
        }
    }
    
    private function addRequiredExtras($sipTempId, $productId, $adisyonNo, $userId) 
    {
        $stmt = $this->db->prepare("
            SELECT 
                ekstra_urun_mlzm_mlzm_id,
                ekstra_urun_mlzm_miktar,
                ekstra_urun_mlzm_birim_ad,
                ekstra_urun_mlzm_ek_fiyat,
                ekstra_urun_mlzm_kampanya
            FROM ekstra_urun_mlzm_tbl 
            WHERE ekstra_urun_mlzm_stk_krt_id = ?
                AND ekstra_urun_mlzm_zorunlu = '1'
                AND (ekstra_urun_mlzm_sure_tip = '0' OR 
                     GETDATE() BETWEEN ekstra_urun_mlzm_tarih1 AND ekstra_urun_mlzm_tarih2)
        ");
        $stmt->execute([$productId]);
        
        while ($extra = $stmt->fetch()) {
            // Ek malzeme kaydını oluştur
            $stmt2 = $this->db->prepare("
                INSERT INTO ekstra_mlzm_ekle_tbl (
                    ekstra_mlzm_ekle_stk_krt_id, ekstra_mlzm_ekle_mlzm_id,
                    ekstra_mlzm_ekle_miktar, ekstra_mlzm_ekle_birim_ad,
                    ekstra_mlzm_ekle_ek_fiyat, ekstra_mlzm_ekle_sip_temp_id,
                    ekstra_mlzm_ekle_adsyon_no, ekstra_mlzm_ekle_ek_kllnc_tnm_id,
                    ekstra_mlzm_ekle_ek_kayit_zaman, ekstra_mlzm_ekle_kampanya,
                    ekstra_mlzm_ekle_zorunlu
                ) VALUES (?, ?, ?, ?, ?, ?, ?, ?, NOW(), ?, '1')
            ");
            $stmt2->execute([
                $productId,
                $extra['ekstra_urun_mlzm_mlzm_id'],
                $extra['ekstra_urun_mlzm_miktar'],
                $extra['ekstra_urun_mlzm_birim_ad'],
                $extra['ekstra_urun_mlzm_ek_fiyat'],
                $sipTempId,
                $adisyonNo,
                $userId,
                $extra['ekstra_urun_mlzm_kampanya']
            ]);
            
            // Ana sipariş tutarına ek fiyatı ekle
            $stmt3 = $this->db->prepare("
                UPDATE sip_temp_tbl 
                SET sip_temp_tutar = sip_temp_tutar + ?
                WHERE sip_temp_id = ?
            ");
            $stmt3->execute([$extra['ekstra_urun_mlzm_ek_fiyat'], $sipTempId]);
        }
    }
    
    private function updateOrderTotal($adisyonNo) 
    {
        $stmt = $this->db->prepare("
            SELECT COALESCE(SUM(sip_temp_tutar), 0) as total
            FROM sip_temp_tbl 
            WHERE sip_temp_adisyon_no = ? AND sip_temp_alt_tip = '0'
        ");
        $stmt->execute([$adisyonNo]);
        $total = $stmt->fetchColumn();
        
        $stmt = $this->db->prepare("
            UPDATE sip_detay_tbl 
            SET sip_detay_tutar = ?
            WHERE sip_detay_adisyon_no = ?
        ");
        $stmt->execute([$total, $adisyonNo]);
    }
    
    private function getOrderItems($adisyonNo) 
    {
        $stmt = $this->db->prepare("
            SELECT 
                st.sip_temp_id as id,
                s.stk_krt_ad as product_name,
                st.sip_temp_miktar as quantity,
                st.sip_temp_porsiyon_miktar as portion,
                st.sip_temp_tutar as total,
                st.sip_temp_durum as status,
                st.sip_temp_ek_kayit_zaman as created_at,
                CASE st.sip_temp_durum 
                    WHEN '0' THEN 'Bekliyor'
                    WHEN '1' THEN 'Gönderildi'
                    WHEN '2' THEN 'Hazırlanıyor'
                    WHEN '3' THEN 'Bekliyor'
                    ELSE 'Bilinmeyen'
                END as status_text
            FROM sip_temp_tbl st
            INNER JOIN stk_krt_tbl s ON st.sip_temp_stk_krt_id = s.stk_krt_id
            WHERE st.sip_temp_adisyon_no = ? AND st.sip_temp_alt_tip = '0'
            ORDER BY st.sip_temp_ek_kayit_zaman DESC
        ");
        $stmt->execute([$adisyonNo]);
        return $stmt->fetchAll();
    }
    
    private function getOrderPayments($adisyonNo) 
    {
        $stmt = $this->db->prepare("
            SELECT 
                odeme_id as id,
                odeme_tutar as amount,
                odeme_tip as payment_type,
                odeme_tarih as created_at,
                CASE odeme_tip
                    WHEN '1' THEN 'Nakit'
                    WHEN '2' THEN 'Kredi Kartı'
                    WHEN '3' THEN 'Yemek Çeki'
                    WHEN '4' THEN 'Açık Hesap'
                    ELSE 'Diğer'
                END as payment_type_text
            FROM odeme_tbl 
            WHERE odeme_adisyon_no = ?
            ORDER BY odeme_tarih DESC
        ");
        $stmt->execute([$adisyonNo]);
        return $stmt->fetchAll();
    }
    
    private function returnMixedProductItems($sipTempId, $adisyonNo, $userId) 
    {
        $stmt = $this->db->prepare("
            SELECT 
                sip_temp_alt_id,
                sip_temp_alt_stk_krt_id,
                sip_temp_alt_miktar,
                sip_temp_alt_tutar
            FROM sip_temp_alt_tbl 
            WHERE sip_temp_alt_ust_id = ?
        ");
        $stmt->execute([$sipTempId]);
        
        while ($altItem = $stmt->fetch()) {
            $stmt2 = $this->db->prepare("
                INSERT INTO sip_iade_alt_tbl (
                    sip_iade_alt_adisyon_no, sip_iade_alt_stk_krt_id, sip_iade_alt_miktar,
                    sip_iade_alt_tutar, sip_iade_alt_sip_temp_alt_id, sip_iade_alt_sip_temp_id,
                    sip_iade_alt_ek_kllnc_tnm_id, sip_iade_alt_ek_kayit_zaman, sip_iade_alt_islem_tip
                ) VALUES (?, ?, ?, ?, ?, ?, ?, NOW(), '0')
            ");
            $stmt2->execute([
                $adisyonNo,
                $altItem['sip_temp_alt_stk_krt_id'],
                $altItem['sip_temp_alt_miktar'],
                $altItem['sip_temp_alt_tutar'],
                $altItem['sip_temp_alt_id'],
                $sipTempId,
                $userId
            ]);
        }
        
        // Alt kalemleri sil
        $stmt = $this->db->prepare("DELETE FROM sip_temp_alt_tbl WHERE sip_temp_alt_ust_id = ?");
        $stmt->execute([$sipTempId]);
    }
}