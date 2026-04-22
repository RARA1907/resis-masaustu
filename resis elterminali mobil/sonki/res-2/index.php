<?php
require_once 'config/session.php';
require_once 'config/database.php';
checkAuth();

$stmt = $conn->query("SELECT * FROM tbl_kat_tanim WHERE kat_durum = 1 ORDER BY tbl_kat_ad");
$katlar = $stmt->fetchAll();
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Resis POS - Kat Seçimi</title>
    <link rel="stylesheet" href="assets/style.css">
    <meta http-equiv="refresh" content="30">
</head>
<body>
    <div class="container">
        <div class="header">
            <h1>Hoş Geldiniz, <?= htmlspecialchars($_SESSION['user_name']) ?></h1>
            <a href="logout.php" class="btn btn-danger btn-sm">Çıkış</a>
        </div>

        <div class="card">
            <h2>Kat Seçimi</h2>
        </div>

        <div class="grid">
            <?php foreach($katlar as $kat): ?>
                <a href="tables.php?floor_id=<?= $kat['tbl_kat_id'] ?>" class="floor-card">
                    <div class="floor-icon">🏢</div>
                    <h3><?= htmlspecialchars($kat['tbl_kat_ad']) ?></h3>
                </a>
            <?php endforeach; ?>
        </div>
    </div>
</body>
</html>