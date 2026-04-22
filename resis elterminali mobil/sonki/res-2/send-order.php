<?php
require_once 'config/session.php';
require_once 'config/database.php';
checkAuth();

$bill_no = $_GET['bill_no'] ?? 0;

// Siparişleri gönder
$stmt = $conn->prepare("UPDATE sip_temp_tbl SET sip_temp_durum = 1, sip_temp_pda_gonder = 2 WHERE sip_temp_adisyon_no = ? AND sip_temp_durum = 0");
$stmt->execute([$bill_no]);

// Masa bilgisini al
$stmt = $conn->prepare("
    SELECT m.masa_kat_id, m.masa_id 
    FROM sip_detay_tbl sd 
    JOIN masa_tbl m ON sd.sip_detay_masa_id = m.masa_id 
    WHERE sd.sip_detay_adisyon_no = ?
");
$stmt->execute([$bill_no]);
$masa = $stmt->fetch();

header("Location: tables.php?floor_id=" . $masa['masa_kat_id']);
exit;
?>