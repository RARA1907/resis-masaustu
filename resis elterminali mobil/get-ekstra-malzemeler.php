<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
checkAuth();

header('Content-Type: application/json');

$product_id = $_GET['product_id'] ?? 0;

if ($product_id == 0) {
    echo json_encode([]);
    exit;
}

$stmt = $conn->prepare("
    SELECT 
        em.ekstra_urun_mlzm_id,
        em.ekstra_urun_mlzm_mlzm_id,
        em.ekstra_urun_mlzm_miktar,
        em.ekstra_urun_mlzm_birim_ad,
        em.ekstra_urun_mlzm_ek_fiyat,
        em.ekstra_urun_mlzm_kampanya,
        s.stk_krt_ad as malzeme_ad
    FROM ekstra_urun_mlzm_tbl em
    JOIN stk_krt_tbl s ON em.ekstra_urun_mlzm_mlzm_id = s.stk_krt_id
    WHERE em.ekstra_urun_mlzm_stk_krt_id = ? 
    AND em.ekstra_urun_mlzm_zorunlu = '0'
    ORDER BY s.stk_krt_ad
");

$stmt->execute([$product_id]);
echo json_encode($stmt->fetchAll(PDO::FETCH_ASSOC));
?>