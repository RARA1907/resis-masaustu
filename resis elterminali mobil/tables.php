<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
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

// Masalar - gönderilmemiş sipariş kontrolü ile
$stmt = $conn->prepare("
    SELECT m.*, 
           CASE WHEN sd.sip_detay_id IS NOT NULL THEN 1 ELSE 0 END as is_occupied,
           sd.sip_detay_adisyon_no,
           sd.sip_detay_tutar,
           (SELECT COUNT(*) 
            FROM sip_temp_tbl st 
            WHERE st.sip_temp_adisyon_no = sd.sip_detay_adisyon_no 
            AND st.sip_temp_durum = 0 
            AND st.sip_temp_miktar > 0) as pending_orders
    FROM masa_tbl m
    LEFT JOIN sip_detay_tbl sd ON m.masa_id = sd.sip_detay_masa_id 
                                AND sd.sip_detay_masa_durum = 0
    WHERE m.masa_kat_id = ? AND m.masa_durum = 1
    ORDER BY m.masa_sirano
");
$stmt->execute([$floor_id]);
$masalar = $stmt->fetchAll();
?>
<!DOCTYPE html>
<html lang="tr">
<head>
     <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
    
    <!-- PWA Meta Tags EKLE -->
    <meta name="mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-status-bar-style" content="black-translucent">
    <meta name="theme-color" content="#667eea">
    <link rel="manifest" href="manifest.json">
    <link rel="apple-touch-icon" href="icons/icon-192.png">
    <title><?= htmlspecialchars($kat['tbl_kat_ad']) ?> - Masalar</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Arial, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }
        
        .container {
            max-width: 1200px;
            margin: 0 auto;
        }
        
        .header {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 30px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
        
        .header h2 {
            color: #333;
            font-size: 24px;
        }
        
        .back-btn {
            background: #6c757d;
            color: white;
            padding: 10px 20px;
            text-decoration: none;
            border-radius: 5px;
            transition: all 0.3s;
        }
        
        .back-btn:hover {
            background: #5a6268;
            transform: translateY(-2px);
        }
        
        .legend {
            background: white;
            padding: 15px;
            border-radius: 10px;
            margin-bottom: 20px;
            display: flex;
            justify-content: center;
            gap: 30px;
            flex-wrap: wrap;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
        }
        
        .legend-item {
            display: flex;
            align-items: center;
            gap: 8px;
            font-size: 14px;
        }
        
        .legend-color {
            width: 20px;
            height: 20px;
            border-radius: 4px;
            border: 2px solid #ddd;
        }
        
        .table-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(150px, 1fr));
            gap: 20px;
        }
        
        .table-card {
            background: white;
            padding: 25px 20px;
            border-radius: 12px;
            text-align: center;
            text-decoration: none;
            color: #333;
            border: 3px solid;
            transition: all 0.3s;
            position: relative;
            overflow: hidden;
            box-shadow: 0 4px 15px rgba(0,0,0,0.08);
        }
        
        .table-card:hover {
            transform: scale(1.05);
            box-shadow: 0 8px 25px rgba(0,0,0,0.15);
        }
        
        /* Boş masa */
        .table-card.available {
            background: linear-gradient(135deg, #e8f5e9 0%, #c8e6c9 100%);
            border-color: #4CAF50;
        }
        
        /* Dolu masa - bekleyen sipariş yok */
        .table-card.occupied {
            background: linear-gradient(135deg, #e3f2fd 0%, #bbdefb 100%);
            border-color: #2196F3;
        }
        
        /* Dolu masa - bekleyen sipariş var */
        .table-card.has-pending {
            background: linear-gradient(135deg, #fff3e0 0%, #ffcc80 100%);
            border-color: #ff9800;
            animation: pulse 2s infinite;
        }
        
        @keyframes pulse {
            0% {
                box-shadow: 0 4px 15px rgba(255, 152, 0, 0.3);
            }
            50% {
                box-shadow: 0 4px 25px rgba(255, 152, 0, 0.5);
            }
            100% {
                box-shadow: 0 4px 15px rgba(255, 152, 0, 0.3);
            }
        }
        
        .notification-badge {
            position: absolute;
            top: -5px;
            right: -5px;
            background: #f44336;
            color: white;
            width: 28px;
            height: 28px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 12px;
            font-weight: bold;
            box-shadow: 0 2px 8px rgba(244, 67, 54, 0.4);
            animation: bounce 1s infinite;
        }
        
        @keyframes bounce {
            0%, 100% {
                transform: translateY(0);
            }
            50% {
                transform: translateY(-5px);
            }
        }
        
        .table-icon {
            font-size: 48px;
            margin-bottom: 12px;
            line-height: 1;
        }
        
        .table-card h3 {
            font-size: 18px;
            margin-bottom: 8px;
            font-weight: 600;
        }
        
        .status {
            font-size: 13px;
            font-weight: bold;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            margin-bottom: 5px;
        }
        
        .table-amount {
            font-size: 16px;
            font-weight: bold;
            color: #333;
            margin-top: 8px;
            padding-top: 8px;
            border-top: 1px solid rgba(0,0,0,0.1);
        }
        
        .occupied .status {
            color: #2196F3;
        }
        
        .available .status {
            color: #4CAF50;
        }
        
        .has-pending .status {
            color: #ff9800;
        }
        
        /* Responsive */
        @media (max-width: 768px) {
            .table-grid {
                grid-template-columns: repeat(auto-fill, minmax(120px, 1fr));
                gap: 15px;
            }
            
            .table-card {
                padding: 20px 15px;
            }
            
            .table-icon {
                font-size: 36px;
            }
            
            .legend {
                gap: 15px;
                font-size: 12px;
            }
        }
        
        /* Durum göstergesi */
        .status-indicator {
            display: inline-block;
            width: 8px;
            height: 8px;
            border-radius: 50%;
            margin-right: 5px;
            animation: blink 2s infinite;
        }
        
        .status-indicator.active {
            background: #4CAF50;
        }
        
        .status-indicator.pending {
            background: #ff9800;
        }
        
        @keyframes blink {
            0%, 100% {
                opacity: 1;
            }
            50% {
                opacity: 0.5;
            }
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <a href="index.php" class="back-btn">← Ana Menü</a>
            <h2><?= htmlspecialchars($kat['tbl_kat_ad']) ?> - Masalar</h2>
            <div style="color: #666; font-size: 14px;">
                <?= date('H:i') ?> • <?= htmlspecialchars($_SESSION['user_name']) ?>
            </div>
        </div>
        
        <div class="legend">
            <div class="legend-item">
                <div class="legend-color" style="background: #c8e6c9; border-color: #4CAF50;"></div>
                <span>Boş Masa</span>
            </div>
            <div class="legend-item">
                <div class="legend-color" style="background: #bbdefb; border-color: #2196F3;"></div>
                <span>Dolu Masa</span>
            </div>
            <div class="legend-item">
                <div class="legend-color" style="background: #ffcc80; border-color: #ff9800;"></div>
                <span>Bekleyen Sipariş</span>
            </div>
        </div>

        <div class="table-grid">
            <?php foreach($masalar as $masa): ?>
                <?php 
                    $card_class = 'available';
                    $icon = '🪑';
                    $status_text = 'Boş';
                    
                    if ($masa['is_occupied']) {
                        if ($masa['pending_orders'] > 0) {
                            $card_class = 'has-pending';
                            $icon = '🔔';
                            $status_text = 'Bekleyen Var';
                        } else {
                            $card_class = 'occupied';
                            $icon = '🍽️';
                            $status_text = 'Dolu';
                        }
                    }
                ?>
                <a href="table-detail.php?table_id=<?= $masa['masa_id'] ?>&bill_no=<?= $masa['sip_detay_adisyon_no'] ?? -1 ?>" 
                   class="table-card <?= $card_class ?>">
                    <?php if ($masa['pending_orders'] > 0): ?>
                        <div class="notification-badge"><?= $masa['pending_orders'] ?></div>
                    <?php endif; ?>
                    <div class="table-icon"><?= $icon ?></div>
                    <h3><?= htmlspecialchars($masa['masa_ad']) ?></h3>
                    <div class="status">
                        <?php if ($masa['is_occupied']): ?>
                            <span class="status-indicator <?= $masa['pending_orders'] > 0 ? 'pending' : 'active' ?>"></span>
                        <?php endif; ?>
                        <?= $status_text ?>
                    </div>
                    <?php if ($masa['is_occupied'] && $masa['sip_detay_tutar'] > 0): ?>
                        <div class="table-amount">
                            ₺<?= number_format($masa['sip_detay_tutar'], 2, ',', '.') ?>
                        </div>
                    <?php endif; ?>
                </a>
            <?php endforeach; ?>
        </div>
    </div>
</body>
</html>