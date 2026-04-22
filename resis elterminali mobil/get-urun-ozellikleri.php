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

// Ürüne tanımlı özellikleri getir (tbl_ekstra_urun tablosundan)
$stmt = $conn->prepare("
    SELECT DISTINCT
        tbl_ekstra_urun_id,
        tbl_ekstra_urun_ozellik_id,
        tbl_ekstra_urun_ozellik_ad
    FROM tbl_ekstra_urun
    WHERE tbl_ekstra_urun_urun_id = ?
    ORDER BY tbl_ekstra_urun_ozellik_ad ASC
");

$stmt->execute([$product_id]);
echo json_encode($stmt->fetchAll(PDO::FETCH_ASSOC));
?>