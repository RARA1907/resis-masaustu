<?php
// RESIS Salon Controller
// api/controllers/SalonController.php

class SalonController 
{
    private $db;
    
    public function __construct() 
    {
        AuthController::requireAuth(); // Yetkilendirme kontrolü
        $this->db = Database::getInstance()->getConnection();
    }
    
    public function getSalons() 
    {
        try {
            // Mevcut tablo yapınıza göre salonları getir
            $stmt = $this->db->prepare("
                SELECT 
                    kat.tbl_kat_id as id,
                    kat.tbl_kat_ad as name,
                    COUNT(masa.masa_id) as table_count,
                    CONCAT(kat.tbl_kat_ad, ' - ', COUNT(masa.masa_id), ' masa') as description
                FROM tbl_kat_tanim kat
                LEFT JOIN masa_tbl masa ON kat.tbl_kat_id = masa.masa_kat_id 
                    AND masa.masa_durum = '1'
                WHERE kat.kat_durum = '1'
                GROUP BY kat.tbl_kat_id, kat.tbl_kat_ad
                ORDER BY kat.tbl_kat_ad
            ");
            
            $stmt->execute();
            $salons = $stmt->fetchAll();
            
            // Her salon için ek bilgiler
            foreach ($salons as &$salon) {
                $salon['occupied_tables'] = $this->getOccupiedTableCount($salon['id']);
                $salon['available_tables'] = $salon['table_count'] - $salon['occupied_tables'];
            }
            
            Logger::info("Salons fetched by user: " . SessionManager::get('username'));
            
            ApiResponse::success($salons);
            
        } catch (Exception $e) {
            Logger::error("Error fetching salons: " . $e->getMessage());
            ApiResponse::error('Salonlar yüklenirken hata oluştu');
        }
    }
    
    private function getOccupiedTableCount($salonId) 
    {
        try {
            $stmt = $this->db->prepare("
                SELECT COUNT(*) as occupied_count
                FROM masa_tbl masa
                INNER JOIN sip_detay_tbl sip ON masa.masa_id = sip.sip_detay_masa_id
                WHERE masa.masa_kat_id = ? 
                    AND masa.masa_durum = '1'
                    AND sip.sip_detay_masa_durum = '0'
            ");
            
            $stmt->execute([$salonId]);
            $result = $stmt->fetch();
            
            return (int) $result['occupied_count'];
            
        } catch (Exception $e) {
            Logger::error("Error counting occupied tables: " . $e->getMessage());
            return 0;
        }
    }
    
    public function getSalonStats($salonId) 
    {
        try {
            // Salon istatistikleri
            $stmt = $this->db->prepare("
                SELECT 
                    COUNT(DISTINCT masa.masa_id) as total_tables,
                    COUNT(DISTINCT CASE WHEN sip.sip_detay_masa_durum = '0' THEN masa.masa_id END) as occupied_tables,
                    COALESCE(SUM(CASE WHEN sip.sip_detay_masa_durum = '0' THEN sip.sip_detay_tutar ELSE 0 END), 0) as total_revenue,
                    COUNT(DISTINCT CASE WHEN sip.sip_detay_masa_durum = '0' THEN sip.sip_detay_adisyon_no END) as active_orders
                FROM masa_tbl masa
                LEFT JOIN sip_detay_tbl sip ON masa.masa_id = sip.sip_detay_masa_id 
                    AND sip.sip_detay_masa_durum = '0'
                WHERE masa.masa_kat_id = ? AND masa.masa_durum = '1'
            ");
            
            $stmt->execute([$salonId]);
            $stats = $stmt->fetch();
            
            $stats['available_tables'] = $stats['total_tables'] - $stats['occupied_tables'];
            $stats['occupancy_rate'] = $stats['total_tables'] > 0 ? 
                round(($stats['occupied_tables'] / $stats['total_tables']) * 100, 2) : 0;
            
            ApiResponse::success($stats);
            
        } catch (Exception $e) {
            Logger::error("Error fetching salon stats: " . $e->getMessage());
            ApiResponse::error('Salon istatistikleri yüklenirken hata oluştu');
        }
    }
}