<!-- index.php dosyasına eklenecek güncelleme -->
<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
checkAuth();

// Kat bilgilerini getir
$stmt = $conn->query("SELECT * FROM tbl_kat_tanim WHERE tbl_kat_durum = 1 ORDER BY tbl_kat_ad");
$katlar = $stmt->fetchAll();
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
    
    <!-- PWA Meta Tags -->
    <meta name="mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-status-bar-style" content="black-translucent">
    <meta name="theme-color" content="#667eea">
    <link rel="manifest" href="manifest.json">
    <link rel="apple-touch-icon" href="icons/icon-192.png">
    
    <title>Resis POS - Ana Sayfa</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        
        body {
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }
        
        .container {
            max-width: 600px;
            margin: 0 auto;
        }
        
        .header {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .header h1 {
            color: #333;
            font-size: 24px;
        }
        
        .logout-btn {
            background: #dc3545;
            color: white;
            padding: 10px 20px;
            text-decoration: none;
            border-radius: 5px;
            font-weight: bold;
        }
        
        .grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
            gap: 20px;
        }
        
        .floor-card {
            background: white;
            padding: 30px;
            border-radius: 10px;
            text-align: center;
            text-decoration: none;
            color: #333;
            box-shadow: 0 4px 6px rgba(0,0,0,0.1);
            transition: all 0.3s;
        }
        
        .floor-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 15px rgba(0,0,0,0.2);
        }
        
        .floor-icon {
            font-size: 48px;
            margin-bottom: 15px;
        }
        
        .floor-card h3 {
            font-size: 20px;
            color: #4CAF50;
        }
        
        /* Özel işlemler bölümü */
        .special-actions {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .special-actions h3 {
            color: #333;
            font-size: 18px;
            margin-bottom: 15px;
            border-bottom: 2px solid #f0f0f0;
            padding-bottom: 10px;
        }
        
        .action-buttons {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));
            gap: 15px;
        }
        
        .action-btn {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px;
            border-radius: 8px;
            text-decoration: none;
            text-align: center;
            font-weight: bold;
            transition: all 0.3s;
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 8px;
        }
        
        .action-btn:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }
        
        .action-btn .icon {
            font-size: 24px;
        }
        
        .action-btn .text {
            font-size: 14px;
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <h1>Hoş Geldiniz, <?= htmlspecialchars($_SESSION['user_name'] ?? 'Kullanıcı') ?></h1>
            <a href="logout.php" class="logout-btn">Çıkış Yap</a>
        </div>

        <!-- Özel İşlemler Bölümü -->
        <div class="special-actions">
            <h3>Hızlı İşlemler</h3>
            <div class="action-buttons">
                <a href="table-transfer.php" class="action-btn">
                    <span class="icon">🔄</span>
                    <span class="text">Hesap Aktar</span>
                </a>
                <a href="reports.php" class="action-btn">
                    <span class="icon">📊</span>
                    <span class="text">Raporlar</span>
                </a>
                <a href="void-list.php" class="action-btn">
                    <span class="icon">❌</span>
                    <span class="text">İadeler</span>
                </a>
            </div>
        </div>

        <!-- Kat Seçimi -->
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