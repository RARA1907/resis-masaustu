<?php
// RESIS Menu Controller
// api/controllers/MenuController.php

class MenuController 
{
    private $db;
    
    public function __construct() 
    {
        AuthController::requireAuth();
        $this->db = Database::getInstance()->getConnection();
    }
    
    public function getCategories() 
    {
        try {
            // Mevcut kodunuzdaki kategori yapısına göre
            $stmt = $this->db->prepare("
                SELECT 
                    Kategori_id as id,
                    Kategori_Ad as name,
                    Kategori_sira as sort_order,
                    Kategori_Grub as group_id
                FROM kategori 
                WHERE Kategori_Grub = '5' AND Kategori_durum = '1'
                ORDER BY Kategori_sira ASC
            ");
            
            $stmt->execute();
            $categories = $stmt->fetchAll();
            
            // Her kategori için ürün sayısını ekle
            foreach ($categories as &$category) {
                $category['product_count'] = $this->getCategoryProductCount($category['id']);
            }
            
            Logger::info("Categories fetched by user: " . SessionManager::get('username'));
            
            ApiResponse::success($categories);
            
        } catch (Exception $e) {
            Logger::error("Error fetching categories: " . $e->getMessage());
            ApiResponse::error('Kategoriler yüklenirken hata oluştu');
        }
    }
    
    public function getProductsByCategory($categoryId) 
    {
        try {
            // Mevcut kodunuzdaki ürün yapısına göre
            $stmt = $this->db->prepare("
                SELECT 
                    s.stk_krt_id as id,
                    s.stk_krt_ad as name,
                    s.stk_krt_satis_fiyat_1 as price,
                    s.stk_krt_satis_tur as sales_type,
                    ku.tbl_kategori_urun_sira_no as sort_order,
                    ? as category_id
                FROM stk_krt_tbl s
                INNER JOIN tbl_kategori_urun ku ON s.stk_krt_id = ku.tbl_kategori_urun_urun_id
                WHERE ku.tbl_kategori_urun_kat_id = ? 
                    AND s.stk_krt_durum = '1'
                    AND s.stk_krt_tip = 'u'
                ORDER BY ku.tbl_kategori_urun_sira_no ASC, s.stk_krt_ad ASC
            ");
            
            $stmt->execute([$categoryId, $categoryId]);
            $products = $stmt->fetchAll();
            
            // Kampanya fiyatlarını kontrol et
            foreach ($products as &$product) {
                $campaignPrice = $this->checkCampaignPrice($product['id'], $product['price']);
                if ($campaignPrice !== null) {
                    $product['original_price'] = $product['price'];
                    $product['price'] = $campaignPrice;
                    $product['is_campaign'] = true;
                } else {
                    $product['is_campaign'] = false;
                }
                
                // Ek malzemeler varsa bildir
                $product['has_extras'] = $this->hasExtraIngredients($product['id']);
                
                // Menü mü kontrol et
                $product['is_menu'] = $this->isMenuProduct($product['id']);
            }
            
            ApiResponse::success($products);
            
        } catch (Exception $e) {
            Logger::error("Error fetching products: " . $e->getMessage());
            ApiResponse::error('Ürünler yüklenirken hata oluştu');
        }
    }
    
    public function getProductDetails($productId) 
    {
        try {
            // Ürün detayları
            $stmt = $this->db->prepare("
                SELECT 
                    s.stk_krt_id as id,
                    s.stk_krt_ad as name,
                    s.stk_krt_satis_fiyat_1 as price,
                    s.stk_krt_satis_tur as sales_type,
                    s.stk_krt_menu as is_menu,
                    t.arg1 as unit_name
                FROM stk_krt_tbl s
                LEFT JOIN tbl_tanim_alt t ON s.stk_krt_brm_id_1 = t.tnm_alt_id
                WHERE s.stk_krt_id = ? AND s.stk_krt_durum = '1'
            ");
            $stmt->execute([$productId]);
            $product = $stmt->fetch();
            
            if (!$product) {
                ApiResponse::error('Ürün bulunamadı');
            }
            
            // Ek özellikler
            $product['extras'] = $this->getProductExtras($productId);
            
            // Menü içeriği
            if ($product['is_menu'] == '1') {
                $product['menu_items'] = $this->getMenuItems($productId);
            }
            
            // Kampanya kontrolü
            $campaignPrice = $this->checkCampaignPrice($productId, $product['price']);
            if ($campaignPrice !== null) {
                $product['original_price'] = $product['price'];
                $product['price'] = $campaignPrice;
                $product['is_campaign'] = true;
            }
            
            ApiResponse::success($product);
            
        } catch (Exception $e) {
            Logger::error("Error fetching product details: " . $e->getMessage());
            ApiResponse::error('Ürün detayları yüklenirken hata oluştu');
        }
    }
    
    private function getCategoryProductCount($categoryId) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT COUNT(*) as product_count
                FROM stk_krt_tbl s
                INNER JOIN tbl_kategori_urun ku ON s.stk_krt_id = ku.tbl_kategori_urun_urun_id
                WHERE ku.tbl_kategori_urun_kat_id = ? 
                    AND s.stk_krt_durum = '1'
                    AND s.stk_krt_tip = 'u'
            ");
            $stmt->execute([$categoryId]);
            return (int) $stmt->fetchColumn();
        } catch (Exception $e) {
            return 0;
        }
    }
    
    private function checkCampaignPrice($productId, $originalPrice) 
    {
        try {
            // Happy hour / kampanya kontrolü (mevcut kodunuzdaki yapıya göre)
            $stmt = $this->db->prepare("
                SELECT tbl_happy_hour_alt_urun_tutar as campaign_price 
                FROM tbl_happy_hour_ust
                INNER JOIN tbl_happy_hour_alt ON tbl_happy_hour_ust_id = tbl_happy_hour_alt_ust_id
                WHERE GETDATE() BETWEEN tbl_happy_hour_bas AND tbl_happy_hour_bit
                    AND (
                        CONVERT(datetime, 
                            STR(DATEPART(hour, GETDATE()), 2) + ':' + 
                            STR(DATEPART(minute, GETDATE()), 2) + ':' + 
                            STR(DATEPART(second, GETDATE()), 2)
                        ) BETWEEN 
                        CONVERT(datetime, 
                            STR(DATEPART(hour, tbl_happy_hour_bas), 2) + ':' + 
                            STR(DATEPART(minute, tbl_happy_hour_bas), 2) + ':' + 
                            STR(DATEPART(second, tbl_happy_hour_bas), 2)
                        ) AND 
                        CONVERT(datetime, 
                            STR(DATEPART(hour, tbl_happy_hour_bit), 2) + ':' + 
                            STR(DATEPART(minute, tbl_happy_hour_bit), 2) + ':' + 
                            STR(DATEPART(second, tbl_happy_hour_bit), 2)
                        )
                    )
                    AND tbl_happy_hour_ust_durum = '1'
                    AND SUBSTRING(tbl_happy_hour_alt_islem_tip, 1, 1) = '1'
                    AND tbl_happy_hour_alt_urun_id = ?
            ");
            $stmt->execute([$productId]);
            $result = $stmt->fetch();
            
            return $result ? (float) $result['campaign_price'] : null;
            
        } catch (Exception $e) {
            return null;
        }
    }
    
    private function hasExtraIngredients($productId) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT COUNT(*) as extra_count
                FROM ekstra_urun_mlzm_tbl 
                WHERE ekstra_urun_mlzm_stk_krt_id = ?
                    AND ekstra_urun_mlzm_zorunlu = '0'
                    AND (ekstra_urun_mlzm_sure_tip = '0' OR 
                         GETDATE() BETWEEN ekstra_urun_mlzm_tarih1 AND ekstra_urun_mlzm_tarih2)
            ");
            $stmt->execute([$productId]);
            return $stmt->fetchColumn() > 0;
        } catch (Exception $e) {
            return false;
        }
    }
    
    private function isMenuProduct($productId) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT stk_krt_menu 
                FROM stk_krt_tbl 
                WHERE stk_krt_id = ?
            ");
            $stmt->execute([$productId]);
            return $stmt->fetchColumn() === '1';
        } catch (Exception $e) {
            return false;
        }
    }
    
    private function getProductExtras($productId) 
    {
        try {
            // Ek malzemeler
            $stmt = $this->db->prepare("
                SELECT 
                    em.ekstra_urun_mlzm_id as id,
                    s.stk_krt_ad as name,
                    em.ekstra_urun_mlzm_miktar as quantity,
                    em.ekstra_urun_mlzm_birim_ad as unit,
                    em.ekstra_urun_mlzm_ek_fiyat as extra_price,
                    em.ekstra_urun_mlzm_zorunlu as is_required,
                    em.ekstra_urun_mlzm_kampanya as is_campaign
                FROM ekstra_urun_mlzm_tbl em
                INNER JOIN stk_krt_tbl s ON em.ekstra_urun_mlzm_mlzm_id = s.stk_krt_id
                WHERE em.ekstra_urun_mlzm_stk_krt_id = ?
                    AND (em.ekstra_urun_mlzm_sure_tip = '0' OR 
                         GETDATE() BETWEEN em.ekstra_urun_mlzm_tarih1 AND em.ekstra_urun_mlzm_tarih2)
                ORDER BY em.ekstra_urun_mlzm_zorunlu DESC, s.stk_krt_ad ASC
            ");
            $stmt->execute([$productId]);
            return $stmt->fetchAll();
        } catch (Exception $e) {
            return [];
        }
    }
    
    private function getMenuItems($productId) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT 
                    mt.menu_tnm_icerik_id as product_id,
                    s.stk_krt_ad as product_name,
                    mt.menu_tnm_miktar as quantity
                FROM menu_tnm_tbl mt
                INNER JOIN stk_krt_tbl s ON mt.menu_tnm_icerik_id = s.stk_krt_id
                WHERE mt.menu_tnm_urun_id = ? AND mt.menu_tnm_durum = '1'
                ORDER BY s.stk_krt_ad ASC
            ");
            $stmt->execute([$productId]);
            return $stmt->fetchAll();
        } catch (Exception $e) {
            return [];
        }
    }
    
    public function searchProducts($query) 
    {
        try {
            $searchTerm = '%' . $query . '%';
            
            $stmt = $this->db->prepare("
                SELECT 
                    s.stk_krt_id as id,
                    s.stk_krt_ad as name,
                    s.stk_krt_satis_fiyat_1 as price,
                    k.Kategori_Ad as category_name
                FROM stk_krt_tbl s
                INNER JOIN tbl_kategori_urun ku ON s.stk_krt_id = ku.tbl_kategori_urun_urun_id
                INNER JOIN kategori k ON ku.tbl_kategori_urun_kat_id = k.Kategori_id
                WHERE s.stk_krt_ad LIKE ?
                    AND s.stk_krt_durum = '1'
                    AND s.stk_krt_tip = 'u'
                    AND k.Kategori_Grub = '5'
                ORDER BY s.stk_krt_ad ASC
                LIMIT 50
            ");
            $stmt->execute([$searchTerm]);
            $products = $stmt->fetchAll();
            
            ApiResponse::success($products);
            
        } catch (Exception $e) {
            Logger::error("Error searching products: " . $e->getMessage());
            ApiResponse::error('Ürün arama sırasında hata oluştu');
        }
    }
}