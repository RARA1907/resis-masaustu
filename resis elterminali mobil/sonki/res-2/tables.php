<?php
require_once 'config/session.php';
require_once 'config/database.php';
checkAuth();

$floor_id = $_GET['floor_id'] ?? 0;

// Kat bilgisi
$stmt = $conn->prepare("SELECT * FROM tbl_kat_tanim WHERE tbl_kat_id = ?");
$stmt->execute([$floor_id]);
$kat = $stmt->fetch();

if (!$kat) {
    header('Location: index.php');
    exit;
}

// Masalar
$stmt = $conn->prepare("
    SELECT m.*, 
           CASE WHEN sd.sip_detay_id IS NOT NULL THEN 1 ELSE 0 END as is_occupied,
           sd.sip_detay_adisyon_no
    FROM masa_tbl m
    LEFT JOIN sip_detay_tbl sd ON m.masa_id = sd.sip_detay_masa_id 
                                AND sd.sip_detay_masa_durum = 0
    WHERE m.masa_kat_id = ? AND m.masa_durum = 1
    ORDER BY m.masa_ad
");
$stmt->execute([$floor_id]);
$masalar = $stmt->fetchAll();
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= htmlspecialchars($kat['tbl_kat_ad']) ?> - Masalar</title>
    <link rel="stylesheet" href="assets/style.css">
    <meta http-equiv="refresh" content="10">
</head>
<body>
    <div class="container">
        <div class="header">
            <a href="index.php" class="btn btn-secondary">← Kat Seçimi</a>
            <h2><?= htmlspecialchars($kat['tbl_kat_ad']) ?></h2>
        </div>

        <div class="table-grid">
            <?php foreach($masalar as $masa): ?>
                <a href="table-detail.php?table_id=<?= $masa['masa_id'] ?>&bill_no=<?= $masa['sip_detay_adisyon_no'] ?? -1 ?>" 
                   class="table-card <?= $masa['is_occupied'] ? 'occupied' : 'available' ?>">
                    <div class="table-icon">
                        <?= $masa['is_occupied'] ? '🍽️' : '🪑' ?>
                    </div>
                    <h3><?= htmlspecialchars($masa['masa_ad']) ?></h3>
                    <span class="status"><?= $masa['is_occupied'] ? 'Dolu' : 'Boş' ?></span>
                </a>
            <?php endforeach; ?>
        </div>
    </div>
</body>
</html>