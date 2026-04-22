<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
checkAuth();

$bill_no = $_GET['bill_no'] ?? 0;
$table_id = $_GET['table_id'] ?? 0;

// Siparişleri gönder
$stmt = $conn->prepare("UPDATE sip_temp_tbl SET  sip_temp_pda_gonder = 2 WHERE sip_temp_adisyon_no = ? AND sip_temp_durum = 0");
$stmt->execute([$bill_no]);

// Masa bilgisi
if ($table_id == 0) {
    $stmt = $conn->prepare("SELECT sip_detay_masa_id FROM sip_detay_tbl WHERE sip_detay_adisyon_no = ?");
    $stmt->execute([$bill_no]);
    $result = $stmt->fetch();
    $table_id = $result['sip_detay_masa_id'] ?? 0;
}

$stmt = $conn->prepare("SELECT masa_kat_id FROM masa_tbl WHERE masa_id = ?");
$stmt->execute([$table_id]);
$masa = $stmt->fetch();

header("Location: tables.php?floor_id=" . $masa['masa_kat_id']);
exit;
?>