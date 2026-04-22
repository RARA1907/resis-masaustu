<?php
require_once 'config/session.php';
require_once 'config/database.php';
checkAuth();

$table_id = $_GET['table_id'] ?? 0;
$bill_no = $_GET['bill_no'] ?? -1;

// Masa bilgisi
$stmt = $conn->prepare("SELECT * FROM masa_tbl WHERE masa_id = ?");
$stmt->execute([$table_id]);
$masa = $stmt->fetch();

if (!$masa) {
    header('Location: index.php');
    exit;
}

// Masa aç
if (isset($_POST['open_table'])) {
    $kuver = $_POST['kuver'] ?? 1;
    
    // Yeni adisyon no
    $stmt = $conn->query("SELECT MAX(sip_detay_adisyon_no) as max_no FROM sip_detay_tbl");
    $result = $stmt->fetch();
    $new_bill_no = ($result['max_no'] ?? 0) + 1;
    
    // Masa aç
    $stmt = $conn->prepare("
        INSERT INTO sip_detay_tbl 
        (sip_detay_masa_id, sip_detay_garson_id, sip_detay_adisyon_no, 
         sip_detay_acilis_tarih, sip_detay_masa_durum, sip_detay_kuver_adet, 
         sip_detay_tutar, sip_detay_indirim_tutar, sip_detay_alt_adisyon, sip_detay_giris)
        VALUES (?, ?, ?, GETDATE(), 0, ?, 0, 0, 0, 3)
    ");
    $stmt->execute([$table_id, $_SESSION['user_id'], $new_bill_no, $kuver]);
    
    header("Location: table-detail.php?table_id=$table_id&bill_no=$new_bill_no");
    exit;
}

// Sipariş sil
if (isset($_POST['delete_item'])) {
    $item_id = $_POST['item_id'];
    
    // Tutar güncelle
    $stmt = $conn->prepare("
        UPDATE sip_detay_tbl 
        SET sip_detay_tutar = sip_detay_tutar - (SELECT sip_temp_tutar FROM sip_temp_tbl WHERE sip_temp_id = ?)
        WHERE sip_detay_adisyon_no = ?
    ");
    $stmt->execute([$item_id, $bill_no]);
    
    // Siparişi sil
    $stmt = $conn->prepare("DELETE FROM sip_temp_tbl WHERE sip_temp_id = ?");
    $stmt->execute([$item_id]);
}

// Masa durumu kontrol
$is_open = false;
$bill_info = null;
$items = [];

if ($bill_no > 0) {
    $stmt = $conn->prepare("SELECT * FROM sip_detay_tbl WHERE sip_detay_adisyon_no = ? AND sip_detay_masa_durum = 0");
    $stmt->execute([$bill_no]);
    $bill_info = $stmt->fetch();
    
    if ($bill_info) {
        $is_open = true;
        
        // Siparişleri getir
        $stmt = $conn->prepare("
            SELECT st.*, sk.stk_krt_ad 
            FROM sip_temp_tbl st
            JOIN stk_krt_tbl sk ON st.sip_temp_stk_krt_id = sk.stk_krt_id
            WHERE st.sip_temp_adisyon_no = ? AND st.sip_temp_alt_tip = 0
            ORDER BY st.sip_temp_id DESC
        ");
        $stmt->execute([$bill_no]);
        $items = $stmt->fetchAll();
    }
}
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= htmlspecialchars($masa['masa_ad']) ?></title>
    <link rel="stylesheet" href="assets/style.css">
</head>
<body>
    <div class="container">
        <div class="header">
            <a href="tables.php?floor_id=<?= $masa['masa_kat_id'] ?>" class="btn btn-secondary">← Masalar</a>
            <h2><?= htmlspecialchars($masa['masa_ad']) ?></h2>
        </div>

        <?php if (!$is_open): ?>
            <div class="card">
                <h3>Masa Kapalı</h3>
                <form method="POST">
                    <div class="form-group">
                        <label>Kuver Sayısı:</label>
                        <select name="kuver" class="form-control">
                            <?php for($i = 1; $i <= 20; $i++): ?>
                                <option value="<?= $i ?>"><?= $i ?></option>
                            <?php endfor; ?>
                        </select>
                    </div>
                    <button type="submit" name="open_table" class="btn btn-success btn-block">Masa Aç</button>
                </form>
            </div>
        <?php else: ?>
            <div class="card info-card">
                <div class="info-row">
                    <span>Açılış:</span>
                    <strong><?= date('H:i', strtotime($bill_info['sip_detay_acilis_tarih'])) ?></strong>
                </div>
                <div class="info-row">
                    <span>Kuver:</span>
                    <strong><?= $bill_info['sip_detay_kuver_adet'] ?></strong>
                </div>
                <div class="info-row">
                    <span>Toplam:</span>
                    <strong class="price">₺<?= number_format($bill_info['sip_detay_tutar'], 2) ?></strong>
                </div>
            </div>

            <div class="action-buttons">
                <a href="add-product.php?table_id=<?= $table_id ?>&bill_no=<?= $bill_no ?>" class="btn btn-primary">
                    ➕ Ürün Ekle
                </a>
                <a href="send-order.php?bill_no=<?= $bill_no ?>" class="btn btn-success">
                    📤 Gönder
                </a>
            </div>

            <?php if (count($items) > 0): ?>
                <div class="card">
                    <h3>Siparişler</h3>
                    <div class="order-list">
                        <?php foreach($items as $item): ?>
                            <div class="order-item <?= $item['sip_temp_durum'] == 0 ? 'pending' : 'sent' ?>">
                                <div class="item-info">
                                    <h4><?= htmlspecialchars($item['stk_krt_ad']) ?></h4>
                                    <span><?= $item['sip_temp_miktar'] ?> adet</span>
                                </div>
                                <div class="item-price">
                                    ₺<?= number_format($item['sip_temp_tutar'], 2) ?>
                                </div>
                                <?php if ($item['sip_temp_durum'] == 0): ?>
                                    <form method="POST" style="display:inline">
                                        <input type="hidden" name="item_id" value="<?= $item['sip_temp_id'] ?>">
                                        <button type="submit" name="delete_item" class="btn btn-danger btn-sm">Sil</button>
                                    </form>
                                <?php endif; ?>
                            </div>
                        <?php endforeach; ?>
                    </div>
                </div>
            <?php endif; ?>
        <?php endif; ?>
    </div>
</body>
</html>