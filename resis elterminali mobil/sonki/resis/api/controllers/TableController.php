<?php
// RESIS Table Controller
// api/controllers/TableController.php

class TableController 
{
    private $db;
    
    public function __construct() 
    {
        AuthController::requireAuth();
        $this->db = Database::getInstance()->getConnection();
    }
    
    public function getTablesBySalon($salonId) 
    {
        try {
            // Mevcut kodunuzdaki masa yapısına göre
            $stmt = $this->db->prepare("
                SELECT 
                    m.masa_id as id,
                    m.masa_ad as name,
                    m.masa_kat_id as salon_id,
                    CASE 
                        WHEN sd.sip_detay_masa_durum = '0' THEN 'occupied'
                        ELSE 'available'
                    END as status,
                    sd.sip_detay_adisyon_no as adisyon_no,
                    COALESCE(sd.sip_detay_tutar, 0) as total_amount,
                    sd.sip_detay_acilis_tarih as start_time,
                    COALESCE(sd.sip_detay_kuver_adet, 0) as kuver_sayisi
                FROM masa_tbl m
                LEFT JOIN sip_detay_tbl sd ON m.masa_id = sd.sip_detay_masa_id 
                    AND sd.sip_detay_masa_durum = '0'
                WHERE m.masa_kat_id = ? AND m.masa_durum = '1'
                ORDER BY m.masa_ad
            ");
            
            $stmt->execute([$salonId]);
            $tables = $stmt->fetchAll();
            
            // Her masa için ek bilgiler
            foreach ($tables as &$table) {
                // Sipariş sayısı
                $table['order_count'] = $this->getTableOrderCount($table['id']);
                
                // Son aktivite zamanı
                if ($table['start_time']) {
                    $table['duration_minutes'] = $this->calculateDuration($table['start_time']);
                }
            }
            
            ApiResponse::success($tables);
            
        } catch (Exception $e) {
            Logger::error("Error fetching tables: " . $e->getMessage());
            ApiResponse::error('Masalar yüklenirken hata oluştu');
        }
    }
    
    public function openTable($tableId, $input) 
    {
        try {
            $kuverSayisi = $input['kuver_sayisi'] ?? 1;
            $userId = SessionManager::get('user_id');
            
            // Masa zaten açık mı kontrol et
            $stmt = $this->db->prepare("
                SELECT sip_detay_adisyon_no 
                FROM sip_detay_tbl 
                WHERE sip_detay_masa_id = ? AND sip_detay_masa_durum = '0'
            ");
            $stmt->execute([$tableId]);
            
            if ($stmt->fetch()) {
                ApiResponse::error('Masa zaten açık');
            }
            
            // Yeni adisyon numarası oluştur
            $adisyonNo = $this->getNextAdisyonNo();
            
            // Masa aç (mevcut kodunuzdaki yapıya göre)
            $stmt = $this->db->prepare("
                INSERT INTO sip_detay_tbl (
                    sip_detay_masa_id, sip_detay_garson_id, sip_detay_adisyon_no,
                    sip_detay_acilis_tarih, sip_detay_masa_durum, sip_detay_kuver_adet,
                    sip_detay_tutar, sip_detay_indirim_tutar, sip_detay_alt_adisyon, 
                    sip_detay_giris
                ) VALUES (?, ?, ?, NOW(), '0', ?, '0', '0', '0', '3')
            ");
            
            $stmt->execute([$tableId, $userId, $adisyonNo, $kuverSayisi]);
            
            Logger::info("Table opened: $tableId by user: " . SessionManager::get('username'));
            
            ApiResponse::success([
                'adisyon_no' => $adisyonNo,
                'kuver_sayisi' => $kuverSayisi
            ], 'Masa başarıyla açıldı');
            
        } catch (Exception $e) {
            Logger::error("Error opening table: " . $e->getMessage());
            ApiResponse::error('Masa açılırken hata oluştu');
        }
    }
    
    public function closeTable($tableId, $input = []) 
    {
        try {
            $userId = SessionManager::get('user_id');
            
            // Masa açık mı kontrol et
            $stmt = $this->db->prepare("
                SELECT sip_detay_adisyon_no, sip_detay_tutar, 
                       (SELECT COALESCE(SUM(odeme_tutar), 0) 
                        FROM odeme_tbl 
                        WHERE odeme_adisyon_no = sip_detay_adisyon_no) as odenen_tutar
                FROM sip_detay_tbl 
                WHERE sip_detay_masa_id = ? AND sip_detay_masa_durum = '0'
            ");
            $stmt->execute([$tableId]);
            $adisyon = $stmt->fetch();
            
            if (!$adisyon) {
                ApiResponse::error('Masa zaten kapalı');
            }
            
            // Ödeme kontrolü
            $kalanTutar = $adisyon['sip_detay_tutar'] - $adisyon['odenen_tutar'];
            if ($kalanTutar > 0.01) { // 1 kuruş tolerans
                ApiResponse::error('Hesap tam olarak ödenmemiş. Kalan: ₺' . number_format($kalanTutar, 2));
            }
            
            // Gönderilmemiş sipariş var mı kontrol et
            $stmt = $this->db->prepare("
                SELECT COUNT(*) as pending_count 
                FROM sip_temp_tbl 
                WHERE sip_temp_adisyon_no = ? AND sip_temp_durum IN ('0', '3')
            ");
            $stmt->execute([$adisyon['sip_detay_adisyon_no']]);
            $pendingOrders = $stmt->fetchColumn();
            
            if ($pendingOrders > 0) {
                ApiResponse::error('Gönderilmemiş siparişler var. Önce siparişleri gönderin.');
            }
            
            // Masayı kapat
            $stmt = $this->db->prepare("
                UPDATE sip_detay_tbl 
                SET sip_detay_kapanis_tarih = NOW(), 
                    sip_detay_masa_durum = '1'
                WHERE sip_detay_masa_id = ? AND sip_detay_masa_durum = '0'
            ");
            $stmt->execute([$tableId]);
            
            Logger::info("Table closed: $tableId by user: " . SessionManager::get('username'));
            
            ApiResponse::success(null, 'Masa başarıyla kapatıldı');
            
        } catch (Exception $e) {
            Logger::error("Error closing table: " . $e->getMessage());
            ApiResponse::error('Masa kapatılırken hata oluştu');
        }
    }
    
    public function getTableDetails($tableId) 
    {
        try {
            // Masa detayları
            $stmt = $this->db->prepare("
                SELECT 
                    m.masa_id as id,
                    m.masa_ad as name,
                    sd.sip_detay_adisyon_no as adisyon_no,
                    sd.sip_detay_kuver_adet as kuver_sayisi,
                    sd.sip_detay_acilis_tarih as start_time,
                    sd.sip_detay_tutar as total_amount,
                    sd.sip_detay_indirim_tutar as discount_amount,
                    k.kullanici_ad as garson_name
                FROM masa_tbl m
                LEFT JOIN sip_detay_tbl sd ON m.masa_id = sd.sip_detay_masa_id 
                    AND sd.sip_detay_masa_durum = '0'
                LEFT JOIN kullanici k ON sd.sip_detay_garson_id = k.kullanici_id
                WHERE m.masa_id = ?
            ");
            $stmt->execute([$tableId]);
            $table = $stmt->fetch();
            
            if (!$table) {
                ApiResponse::error('Masa bulunamadı');
            }
            
            // Aktif siparişler
            if ($table['adisyon_no']) {
                $table['orders'] = $this->getTableOrders($table['adisyon_no']);
                $table['payments'] = $this->getTablePayments($table['adisyon_no']);
            }
            
            ApiResponse::success($table);
            
        } catch (Exception $e) {
            Logger::error("Error fetching table details: " . $e->getMessage());
            ApiResponse::error('Masa detayları yüklenirken hata oluştu');
        }
    }
    
    public function changeKuver($tableId, $input) 
    {
        try {
            $newKuverSayisi = $input['kuver_sayisi'] ?? 1;
            
            $stmt = $this->db->prepare("
                UPDATE sip_detay_tbl 
                SET sip_detay_kuver_adet = ?
                WHERE sip_detay_masa_id = ? AND sip_detay_masa_durum = '0'
            ");
            $stmt->execute([$newKuverSayisi, $tableId]);
            
            if ($stmt->rowCount() === 0) {
                ApiResponse::error('Masa bulunamadı veya kapalı');
            }
            
            Logger::info("Kuver changed for table $tableId to $newKuverSayisi by user: " . SessionManager::get('username'));
            
            ApiResponse::success(null, 'Kuver sayısı güncellendi');
            
        } catch (Exception $e) {
            Logger::error("Error changing kuver: " . $e->getMessage());
            ApiResponse::error('Kuver sayısı değiştirilirken hata oluştu');
        }
    }
    
    private function getNextAdisyonNo() 
    {
        $stmt = $this->db->prepare("
            SELECT COALESCE(MAX(sip_detay_adisyon_no), 0) + 1 as next_adisyon 
            FROM sip_detay_tbl
        ");
        $stmt->execute();
        return $stmt->fetchColumn();
    }
    
    private function getTableOrderCount($tableId) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT COUNT(*) as order_count 
                FROM sip_temp_tbl st
                INNER JOIN sip_detay_tbl sd ON st.sip_temp_adisyon_no = sd.sip_detay_adisyon_no
                WHERE sd.sip_detay_masa_id = ? AND sd.sip_detay_masa_durum = '0'
            ");
            $stmt->execute([$tableId]);
            return (int) $stmt->fetchColumn();
        } catch (Exception $e) {
            return 0;
        }
    }
    
    private function calculateDuration($startTime) 
    {
        $start = new DateTime($startTime);
        $now = new DateTime();
        $diff = $now->diff($start);
        return ($diff->h * 60) + $diff->i; // Dakika cinsinden
    }
    
    private function getTableOrders($adisyonNo) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT 
                    st.sip_temp_id as id,
                    s.stk_krt_ad as product_name,
                    st.sip_temp_miktar as quantity,
                    st.sip_temp_porsiyon_miktar as portion,
                    st.sip_temp_tutar as total,
                    st.sip_temp_durum as status,
                    st.sip_temp_ek_kayit_zaman as created_at
                FROM sip_temp_tbl st
                INNER JOIN stk_krt_tbl s ON st.sip_temp_stk_krt_id = s.stk_krt_id
                WHERE st.sip_temp_adisyon_no = ? AND st.sip_temp_alt_tip = '0'
                ORDER BY st.sip_temp_ek_kayit_zaman DESC
            ");
            $stmt->execute([$adisyonNo]);
            return $stmt->fetchAll();
        } catch (Exception $e) {
            return [];
        }
    }
    
    private function getTablePayments($adisyonNo) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT 
                    odeme_id as id,
                    odeme_tutar as amount,
                    odeme_tip as payment_type,
                    odeme_tarih as created_at
                FROM odeme_tbl 
                WHERE odeme_adisyon_no = ?
                ORDER BY odeme_tarih DESC
            ");
            $stmt->execute([$adisyonNo]);
            return $stmt->fetchAll();
        } catch (Exception $e) {
            return [];
        }
    }
}