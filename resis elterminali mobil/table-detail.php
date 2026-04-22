<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
checkAuth();

$table_id = $_GET['table_id'] ?? 0;
$bill_no = $_GET['bill_no'] ?? -1;

// Kullanıcı yetkisini kontrol et (iade için)
$stmt = $conn->prepare("
    SELECT kullanici_yetki_durum 
    FROM kullanici_yetki_tbl 
    WHERE kullanici_yetki_yetki_id = '14' 
    AND kullanici_yetki_kullanici_id = ?
");
$stmt->execute([$_SESSION['user_id']]);
$iade_yetki = $stmt->fetch();
$can_return = ($iade_yetki && $iade_yetki['kullanici_yetki_durum'] == '1') ? true : false;
// Boş masa kapatma
if (isset($_POST['close_empty_table'])) {
    $bill_no_to_close = $_POST['bill_no'];
    
    $stmt = $conn->prepare("SELECT COUNT(*) as cnt FROM sip_temp_tbl WHERE sip_temp_adisyon_no = ?");
    $stmt->execute([$bill_no_to_close]);
    $check = $stmt->fetch();
    
    if ($check['cnt'] == 0) {
        $stmt = $conn->prepare("DELETE FROM sip_detay_tbl WHERE sip_detay_adisyon_no = ?");
        $stmt->execute([$bill_no_to_close]);
    }
    
    echo json_encode(['success' => true]);
    exit;
}
// Masa bilgisi
$stmt = $conn->prepare("SELECT * FROM masa_tbl WHERE masa_id = ?");
$stmt->execute([$table_id]);
$masa = $stmt->fetch();

if (!$masa) {
    header('Location: index.php');
    exit;
}



// 30 dakika boş masa kontrolü
if ($bill_no > 0) {
    $stmt = $conn->prepare("
        SELECT st.*, 
               (SELECT COUNT(*) FROM sip_temp_tbl WHERE sip_temp_adisyon_no = st.sip_detay_adisyon_no) as urun_sayisi
        FROM sip_detay_tbl st 
        WHERE st.sip_detay_adisyon_no = ? AND st.sip_detay_masa_durum = 0
    ");
    $stmt->execute([$bill_no]);
    $bill_check = $stmt->fetch();
    
    if ($bill_check && $bill_check['urun_sayisi'] == 0) {
        $acilis = strtotime($bill_check['sip_detay_acilis_tarih']);
        $simdi = time();
        $gecen_dakika = ($simdi - $acilis) / 60;
        
        // 30 dakikadan fazla boş kalmışsa otomatik kapat
        if ($gecen_dakika > 30) {
            $stmt = $conn->prepare("DELETE FROM sip_detay_tbl WHERE sip_detay_adisyon_no = ?");
            $stmt->execute([$bill_no]);
            header("Location: tables.php?floor_id=" . $masa['masa_kat_id']);
            exit;
        }
    }
}



// Masa aç
if (isset($_POST['open_table'])) {
    $kuver = $_POST['kuver'] ?? 1;
    
    $stmt = $conn->query("SELECT ISNULL(MAX(sip_detay_adisyon_no), 0) + 1 as new_no FROM sip_detay_tbl");
    $result = $stmt->fetch();
    $new_bill_no = $result['new_no'];
    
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

// Kuver değiştir
if (isset($_POST['change_kuver'])) {
    $new_kuver = $_POST['new_kuver'] ?? 1;
    
    if ($bill_no > 0 && $new_kuver > 0) {
        $stmt = $conn->prepare("
            UPDATE sip_detay_tbl 
            SET sip_detay_kuver_adet = ? 
            WHERE sip_detay_adisyon_no = ? AND sip_detay_masa_durum = 0
        ");
        $stmt->execute([$new_kuver, $bill_no]);
        
        header("Location: table-detail.php?table_id=$table_id&bill_no=$bill_no");
        exit;
    }
}

// Sipariş sil
if (isset($_POST['delete_item'])) {
    $item_id = $_POST['item_id'];
    
    $stmt = $conn->prepare("SELECT sip_temp_tutar FROM sip_temp_tbl WHERE sip_temp_id = ?");
    $stmt->execute([$item_id]);
    $item = $stmt->fetch();
    
    if ($item) {
        $stmt = $conn->prepare("UPDATE sip_detay_tbl SET sip_detay_tutar = sip_detay_tutar - ? WHERE sip_detay_adisyon_no = ?");
        $stmt->execute([$item['sip_temp_tutar'], $bill_no]);
        
        $stmt = $conn->prepare("DELETE FROM sip_temp_tbl WHERE sip_temp_id = ?");
        $stmt->execute([$item_id]);
    }
}

// Tek ürün gönder
if (isset($_POST['send_single_item'])) {
    $item_id = $_POST['item_id'];
    
    $stmt = $conn->prepare("UPDATE sip_temp_tbl SET sip_temp_durum = 1, sip_temp_pda_gonder = 2 WHERE sip_temp_id = ?");
    $stmt->execute([$item_id]);
}

// İade al
if (isset($_POST['return_item']) && $can_return) {
    $item_id = $_POST['item_id'];
    $return_qty = $_POST['return_qty'] ?? 1;
    $return_reason = $_POST['return_reason'] ?? 'İade';
    
    $stmt = $conn->prepare("SELECT * FROM sip_temp_tbl WHERE sip_temp_id = ?");
    $stmt->execute([$item_id]);
    $original_item = $stmt->fetch();
    
    if ($original_item && $return_qty <= $original_item['sip_temp_miktar']) {
        $birim_fiyat = $original_item['sip_temp_tutar'] / $original_item['sip_temp_miktar'];
        $iade_tutar = $birim_fiyat * $return_qty;
        
        $stmt = $conn->prepare("
            INSERT INTO sip_iade_tbl 
            (sip_iade_adisyon_no, sip_iade_stk_krt_id, sip_iade_miktar, sip_iade_tutar, 
             sip_iade_sip_temp_id, sip_iade_ek_kllnc_tnm_id, sip_iade_ek_kayit_zaman, sip_iade_islem_tip)
            VALUES (?, ?, ?, ?, ?, ?, GETDATE(), '6')
        ");
        $stmt->execute([
            $bill_no, 
            $original_item['sip_temp_stk_krt_id'],
            $return_qty,
            $iade_tutar,
            $item_id,
            $_SESSION['user_id']
        ]);
        
        if ($return_qty == $original_item['sip_temp_miktar']) {
            $stmt = $conn->prepare("DELETE FROM sip_temp_tbl WHERE sip_temp_id = ?");
            $stmt->execute([$item_id]);
        } else {
            $kalan_miktar = $original_item['sip_temp_miktar'] - $return_qty;
            $kalan_tutar = $original_item['sip_temp_tutar'] - $iade_tutar;
            
            $stmt = $conn->prepare("
                UPDATE sip_temp_tbl 
                SET sip_temp_miktar = ?, sip_temp_tutar = ? 
                WHERE sip_temp_id = ?
            ");
            $stmt->execute([$kalan_miktar, $kalan_tutar, $item_id]);
        }
        
        $stmt = $conn->prepare("UPDATE sip_detay_tbl SET sip_detay_tutar = sip_detay_tutar - ? WHERE sip_detay_adisyon_no = ?");
        $stmt->execute([$iade_tutar, $bill_no]);
    }
}

// Ürüne not ekle
if (isset($_POST['add_note'])) {
    $item_id = (int) ($_POST['item_id'] ?? 0);
    $note = limit_sip_temp_note($_POST['note'] ?? '');
    
    $stmt = $conn->prepare("UPDATE sip_temp_tbl SET sip_temp_alt_ad = ? WHERE sip_temp_id = ?");
    $stmt->execute([$note, $item_id]);
}

// Masa durumu
$is_open = false;
$bill_info = null;
$items = [];

if ($bill_no > 0) {
    $stmt = $conn->prepare("SELECT * FROM sip_detay_tbl WHERE sip_detay_adisyon_no = ? AND sip_detay_masa_durum = 0");
    $stmt->execute([$bill_no]);
    $bill_info = $stmt->fetch();
    
    if ($bill_info) {
        $is_open = true;
        
        $stmt = $conn->prepare("
            SELECT st.*, sk.stk_krt_ad, sk.stk_krt_satis_tur 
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
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
    
    <!-- PWA Meta Tags -->
    <meta name="mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-status-bar-style" content="black-translucent">
    <meta name="theme-color" content="#667eea">
    <link rel="manifest" href="manifest.json">
    <link rel="apple-touch-icon" href="icons/icon-192.png">
    <title><?= htmlspecialchars($masa['masa_ad']) ?></title>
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
            max-width: 800px;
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
        }
        
        .card {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .info-card {
            background: #f8f9fa;
        }
        
        .info-row {
            display: flex;
            justify-content: space-between;
            padding: 10px 0;
            border-bottom: 1px solid #dee2e6;
        }
        
        .info-row:last-child {
            border-bottom: none;
        }
        
        .price {
            color: #28a745;
            font-size: 20px;
            font-weight: bold;
        }
        
        .form-group {
            margin-bottom: 20px;
        }
        
        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
        }
        
        .form-control {
            width: 100%;
            padding: 10px;
            border: 1px solid #ced4da;
            border-radius: 5px;
            font-size: 16px;
        }
        
        .btn {
            padding: 12px 24px;
            border: none;
            border-radius: 5px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
            text-align: center;
            transition: all 0.3s;
        }
        
        .btn:hover {
            transform: translateY(-2px);
        }
        
        .btn-success {
            background: #28a745;
            color: white;
        }
        
        .btn-success:hover {
            background: #218838;
        }
        
        .btn-primary {
            background: #007bff;
            color: white;
        }
        
        .btn-primary:hover {
            background: #0069d9;
        }
        
        .btn-danger {
            background: #dc3545;
            color: white;
        }
        
        .btn-danger:hover {
            background: #c82333;
        }
        
        .btn-warning {
            background: #ffc107;
            color: #212529;
        }
        
        .btn-warning:hover {
            background: #e0a800;
        }
        
        .btn-info {
            background: #17a2b8;
            color: white;
        }
        
        .btn-info:hover {
            background: #138496;
        }
        
        .btn-block {
            display: block;
            width: 100%;
        }
        
        .action-buttons {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
            margin-bottom: 20px;
        }
        
        .order-list {
            max-height: 500px;
            overflow-y: auto;
        }
        
        .order-item {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 15px;
            border-bottom: 1px solid #dee2e6;
            background: #fff;
            border-radius: 8px;
            margin-bottom: 10px;
        }
        
        .order-item.pending {
            background: #fff3cd;
            border-left: 4px solid #ffc107;
        }
        
        .order-item.sent {
            background: #d4edda;
            border-left: 4px solid #28a745;
        }
        
        .order-item.returned {
            background: #f8d7da;
            border-left: 4px solid #dc3545;
        }
        
        .item-info {
            flex: 1;
        }
        
        .item-info h4 {
            margin: 0 0 5px 0;
            color: #333;
        }
        
        .item-info span {
            color: #6c757d;
            font-size: 14px;
            display: block;
            margin-top: 3px;
        }
        
        .item-note {
            color: #007bff;
            font-style: italic;
            font-size: 13px;
        }
        
        .item-actions {
            display: flex;
            flex-direction: column;
            align-items: flex-end;
            gap: 8px;
        }
        
        .item-price {
            font-weight: bold;
            color: #28a745;
            font-size: 18px;
            margin-bottom: 5px;
        }
        
        .btn-sm {
            padding: 5px 10px;
            font-size: 13px;
        }
        
        .btn-group {
            display: flex;
            gap: 5px;
        }
        
        .modal {
            display: none;
            position: fixed;
            z-index: 1000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
        }
        
        .modal-content {
            background-color: white;
            margin: 15% auto;
            padding: 30px;
            border-radius: 10px;
            width: 90%;
            max-width: 400px;
            box-shadow: 0 5px 30px rgba(0,0,0,0.3);
        }
        
        .modal-header {
            margin-bottom: 20px;
        }
        
        .modal-header h3 {
            margin: 0;
            color: #333;
        }
        
        .modal-body {
            margin-bottom: 20px;
        }
        
        .modal-footer {
            display: flex;
            gap: 10px;
            justify-content: flex-end;
        }
        
        .close {
            color: #aaa;
            float: right;
            font-size: 28px;
            font-weight: bold;
            cursor: pointer;
        }
        
        .close:hover {
            color: #000;
        }
        
        .qty-selector {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 15px;
            margin: 15px 0;
        }
        
        .qty-btn-control {
            width: 50px;
            height: 50px;
            border: none;
            border-radius: 8px;
            font-size: 24px;
            font-weight: bold;
            cursor: pointer;
            transition: all 0.3s;
        }
        
        .qty-btn-control:disabled {
            opacity: 0.5;
            cursor: not-allowed;
        }
        
        .qty-display {
            font-size: 28px;
            font-weight: bold;
            min-width: 60px;
            text-align: center;
            padding: 10px;
            background: #f8f9fa;
            border-radius: 8px;
        }
        
        @media (max-width: 600px) {
            .action-buttons {
                grid-template-columns: 1fr;
            }
            
            .btn-group {
                flex-wrap: wrap;
            }
            
            .order-item {
                flex-direction: column;
                align-items: flex-start;
            }
            
            .item-actions {
                width: 100%;
                flex-direction: row;
                justify-content: space-between;
                margin-top: 10px;
            }
        }
    </style>
</head>
<body>
    <div class="container">
     <div class="header">
    <a href="javascript:void(0)" onclick="goBack()" class="back-btn">← Masalar</a>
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
                                <option value="<?= $i ?>"><?= $i ?> Kişi</option>
                            <?php endfor; ?>
                        </select>
                    </div>
                    <button type="submit" name="open_table" class="btn btn-success btn-block">MASA AÇ</button>
                </form>
            </div>
        <?php else: ?>
            <div class="card info-card">
                <div class="info-row">
                    <span>Açılış Saati:</span>
                    <strong><?= date('H:i', strtotime($bill_info['sip_detay_acilis_tarih'])) ?></strong>
                </div>
                <div class="info-row">
                    <span>Kuver:</span>
                    <div style="display: flex; align-items: center; gap: 10px;">
                        <strong style="font-size: 18px;"><?= $bill_info['sip_detay_kuver_adet'] ?> Kişi</strong>
                        <button onclick="showKuverModal()" class="btn btn-warning" style="padding: 6px 12px; font-size: 16px; border-radius: 5px; cursor: pointer;">
                            ✏️ Kuver Düzelt
                        </button>
                    </div>
                </div>
                <div class="info-row">
                    <span>Toplam Tutar:</span>
                    <strong class="price">₺<?= number_format($bill_info['sip_detay_tutar'], 2, ',', '.') ?></strong>
                </div>
            </div>

       <div class="action-buttons" style="display: grid; grid-template-columns: repeat(4, 1fr); gap: 5px;">
    <a href="add-product.php?table_id=<?= $table_id ?>&bill_no=<?= $bill_no ?>" class="btn btn-primary" style="padding: 10px 5px; font-size: 14px;">
        ➕<br>Ekle
    </a>
    <a href="send-order.php?bill_no=<?= $bill_no ?>&table_id=<?= $table_id ?>" class="btn btn-success" style="padding: 10px 5px; font-size: 14px;">
        📤<br>Gönder
    </a>
    <button id="printReceiptBtn" onclick="printReceipt()" class="btn btn-info" style="padding: 10px 5px; font-size: 14px;">
        🖨️<br>Adisyon
    </button>
    <button onclick="closeTable()" class="btn btn-danger" style="padding: 10px 5px; font-size: 14px;">
        💳<br>Hesap
    </button>
</div>

            <?php if (count($items) > 0): ?>
                <div class="card">
                    <h3 style="margin-bottom: 15px;">Siparişler</h3>
                    <div class="order-list">
                        <?php foreach($items as $item): ?>
                            <?php 
                                $status_class = 'pending';
                                if ($item['sip_temp_miktar'] < 0) {
                                    $status_class = 'returned';
                                } elseif ($item['sip_temp_durum'] == 1) {
                                    $status_class = 'sent';
                                }
                            ?>
                            <div class="order-item <?= $status_class ?>">
                                <div class="item-info">
                                    <h4><?= htmlspecialchars($item['stk_krt_ad']) ?></h4>
                                    <span>
                                        <?= htmlspecialchars(format_sip_miktar_html($item['sip_temp_miktar'], is_gramaj_satis_tur($item['stk_krt_satis_tur'] ?? null))) ?>
                                    </span>
                                    <?php if (!empty($item['sip_temp_alt_ad'])): ?>
                                        <span class="item-note">📝 <?= htmlspecialchars($item['sip_temp_alt_ad']) ?></span>
                                    <?php endif; ?>
                                </div>
                                <div class="item-actions">
                                    <span class="item-price">₺<?= number_format(abs($item['sip_temp_tutar']), 2, ',', '.') ?></span>
                                    <div class="btn-group">
                                        <?php if ($item['sip_temp_durum'] == 0 && $item['sip_temp_miktar'] > 0): ?>
                                            <form method="POST" style="margin: 0;">
                                                <input type="hidden" name="item_id" value="<?= $item['sip_temp_id'] ?>">
                                                <button type="submit" name="send_single_item" class="btn btn-success btn-sm">Gönder</button>
                                            </form>
                                            <button type="button" onclick='showNoteModal(<?= (int)$item['sip_temp_id'] ?>, <?= json_encode($item['stk_krt_ad'], JSON_UNESCAPED_UNICODE | JSON_HEX_TAG | JSON_HEX_APOS) ?>, <?= json_encode($item['sip_temp_alt_ad'] ?? '', JSON_UNESCAPED_UNICODE | JSON_HEX_TAG | JSON_HEX_APOS) ?>)' class="btn btn-info btn-sm">Not</button>
                                            <form method="POST" style="margin: 0;">
                                                <input type="hidden" name="item_id" value="<?= $item['sip_temp_id'] ?>">
                                                <button type="submit" name="delete_item" class="btn btn-danger btn-sm">Sil</button>
                                            </form>
                                        <?php elseif ($item['sip_temp_durum'] == 1 && $can_return && $item['sip_temp_miktar'] > 0): ?>
                                            <button onclick="showReturnModal(<?= $item['sip_temp_id'] ?>, '<?= htmlspecialchars(addslashes($item['stk_krt_ad'])) ?>', <?= $item['sip_temp_miktar'] ?>)" class="btn btn-warning btn-sm">İade</button>
                                        <?php endif; ?>
                                    </div>
                                </div>
                            </div>
                        <?php endforeach; ?>
                    </div>
                </div>
            <?php endif; ?>
        <?php endif; ?>
    </div>

    <!-- Not Ekleme Modal -->
    <div id="noteModal" class="modal">
        <div class="modal-content">
            <div class="modal-header">
                <span class="close" onclick="closeNoteModal()">&times;</span>
                <h3 id="noteProductName">Ürüne Not Ekle</h3>
            </div>
            <form method="POST">
                <input type="hidden" id="noteItemId" name="item_id">
                <div class="modal-body">
                    <textarea name="note" id="noteTextarea" class="form-control" rows="4" maxlength="<?= (int) SIP_TEMP_NOTE_MAX ?>" placeholder="Not / açıklama (en fazla <?= (int) SIP_TEMP_NOTE_MAX ?> karakter)"></textarea>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" onclick="closeNoteModal()">İptal</button>
                    <button type="submit" name="add_note" class="btn btn-success btn-sm">Kaydet</button>
                </div>
            </form>
        </div>
    </div>

    <!-- Kuver Düzeltme Modal -->
    <div id="kuverModal" class="modal">
        <div class="modal-content">
            <div class="modal-header">
                <span class="close" onclick="closeKuverModal()">&times;</span>
                <h3>Kuver Düzeltme</h3>
            </div>
            <form method="POST">
                <input type="hidden" name="change_kuver" value="1">
                <div class="modal-body">
                    <label>Kuver Sayısı:</label>
                    <select name="new_kuver" id="newKuverSelect" class="form-control" style="font-size: 18px; padding: 15px; margin-top: 10px;">
                        <?php 
                        $current_kuver = $bill_info ? $bill_info['sip_detay_kuver_adet'] : 1;
                        for($i = 1; $i <= 20; $i++): ?>
                            <option value="<?= $i ?>" <?= ($i == $current_kuver) ? 'selected' : '' ?>>
                                <?= $i ?> Kişi
                            </option>
                        <?php endfor; ?>
                    </select>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" onclick="closeKuverModal()">İptal</button>
                    <button type="submit" class="btn btn-success btn-sm">Kaydet</button>
                </div>
            </form>
        </div>
    </div>

    <!-- İade Modal -->
    <div id="returnModal" class="modal">
        <div class="modal-content">
            <div class="modal-header">
                <span class="close" onclick="closeReturnModal()">&times;</span>
                <h3 id="returnProductName">Ürün İade</h3>
            </div>
            <form method="POST">
                <input type="hidden" id="returnItemId" name="item_id">
                <input type="hidden" id="returnQtyInput" name="return_qty" value="1">
                <div class="modal-body">
                    <label>İade Miktarı:</label>
                    
                    <div class="qty-selector">
                        <button type="button" class="qty-btn-control btn-danger" onclick="decreaseReturnQty()" id="decreaseBtn">−</button>
                        <div class="qty-display" id="returnQtyDisplay">1</div>
                        <button type="button" class="qty-btn-control btn-success" onclick="increaseReturnQty()" id="increaseBtn">+</button>
                    </div>
                    
                    <div style="text-align: center; color: #666; font-size: 14px; margin-top: 10px;">
                        Maksimum: <span id="maxReturnQty" style="font-weight: bold;">1</span> adet
                    </div>
                    
                    <label style="margin-top:20px">İade Nedeni:</label>
                    <select name="return_reason" class="form-control">
                        <option value="Müşteri isteği">Müşteri isteği</option>
                        <option value="Yanlış sipariş">Yanlış sipariş</option>
                        <option value="Ürün kalite sorunu">Ürün kalite sorunu</option>
                        <option value="Diğer">Diğer</option>
                    </select>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" onclick="closeReturnModal()">İptal</button>
                    <button type="submit" name="return_item" class="btn btn-warning btn-sm">İade Et</button>
                </div>
            </form>
        </div>
    </div>

    <script>
        // Not Modal İşlemleri
        function showNoteModal(itemId, productName, currentNote) {
            document.getElementById('noteItemId').value = itemId;
            document.getElementById('noteProductName').textContent = productName + ' - Not / Açıklama';
            var ta = document.getElementById('noteTextarea');
            if (ta) ta.value = (currentNote !== undefined && currentNote !== null) ? currentNote : '';
            document.getElementById('noteModal').style.display = 'block';
        }
        
        function closeNoteModal() {
            document.getElementById('noteModal').style.display = 'none';
        }
		
		
		function goBack() {
    <?php if ($is_open && count($items) == 0): ?>
        if (confirm('Masada ürün yok. Masa kapatılsın mı?\n\nEvet: Masayı kapat\nİptal: Masayı açık bırak')) {
            const formData = new FormData();
            formData.append('close_empty_table', '1');
            formData.append('bill_no', '<?= $bill_no ?>');
            
            fetch('', {
                method: 'POST',
                body: formData
            })
            .then(() => {
                window.location.href = 'tables.php?floor_id=<?= $masa['masa_kat_id'] ?>';
            });
        } else {
            window.location.href = 'tables.php?floor_id=<?= $masa['masa_kat_id'] ?>';
        }
    <?php else: ?>
        window.location.href = 'tables.php?floor_id=<?= $masa['masa_kat_id'] ?>';
    <?php endif; ?>
}
        
        // İade Modal İşlemleri
        let maxReturnQuantity = 1;
        let currentReturnQty = 1;
        
        function showReturnModal(itemId, productName, maxQty) {
            document.getElementById('returnItemId').value = itemId;
            document.getElementById('returnProductName').textContent = productName + ' - İade';
            maxReturnQuantity = parseInt(maxQty);
            currentReturnQty = 1;
            document.getElementById('maxReturnQty').textContent = maxQty;
            updateReturnQtyDisplay();
            document.getElementById('returnModal').style.display = 'block';
        }
        
        function updateReturnQtyDisplay() {
            document.getElementById('returnQtyDisplay').textContent = currentReturnQty;
            document.getElementById('returnQtyInput').value = currentReturnQty;
            
            // Buton durumlarını kontrol et
            document.getElementById('decreaseBtn').disabled = (currentReturnQty <= 1);
            document.getElementById('increaseBtn').disabled = (currentReturnQty >= maxReturnQuantity);
        }
        
        function increaseReturnQty() {
            if (currentReturnQty < maxReturnQuantity) {
                currentReturnQty++;
                updateReturnQtyDisplay();
            }
        }
        
        function decreaseReturnQty() {
            if (currentReturnQty > 1) {
                currentReturnQty--;
                updateReturnQtyDisplay();
            }
        }
        
        function closeReturnModal() {
            document.getElementById('returnModal').style.display = 'none';
        }
        
        // Kuver Modal İşlemleri
        function showKuverModal() {
            document.getElementById('kuverModal').style.display = 'block';
            // Mevcut kuver sayısını seçili yap
            <?php if ($bill_info): ?>
            document.getElementById('newKuverSelect').value = <?= $bill_info['sip_detay_kuver_adet'] ?>;
            <?php endif; ?>
        }
        
        function closeKuverModal() {
            document.getElementById('kuverModal').style.display = 'none';
        }
        
        // Adisyon yazdırma
        function printReceipt() {
            if (confirm('Adisyon yazdırılsın mı?')) {
                // Butonu devre dışı bırak ve loading göster
                const printBtn = document.getElementById('printReceiptBtn');
                if (!printBtn) return;
                
                const originalText = printBtn.innerHTML;
                printBtn.disabled = true;
                printBtn.innerHTML = '🖨️<br>Yazdırılıyor...';
                
                fetch('print-receipt-simple.php?bill_no=<?= $bill_no ?>&table_id=<?= $table_id ?>')
                    .then(response => response.json())
                    .then(data => {
                        // Butonu tekrar aktif et
                        printBtn.disabled = false;
                        printBtn.innerHTML = originalText;
                        
                        if (data.success) {
                            // Başarı mesajı göster
                            showNotification('✅ Adisyon başarıyla yazdırıldı!', 'success');
                        } else {
                            // Hata mesajı göster
                            showNotification('❌ Yazdırma hatası: ' + data.message, 'error');
                        }
                    })
                    .catch(error => {
                        // Butonu tekrar aktif et
                        printBtn.disabled = false;
                        printBtn.innerHTML = originalText;
                        
                        showNotification('❌ Bağlantı hatası: ' + error.message, 'error');
                    });
            }
        }
        
        // Bildirim gösterme fonksiyonu
        function showNotification(message, type) {
            // Mevcut bildirimi kaldır
            const existing = document.getElementById('notification');
            if (existing) {
                existing.remove();
            }
            
            // Yeni bildirim oluştur
            const notification = document.createElement('div');
            notification.id = 'notification';
            notification.style.cssText = `
                position: fixed;
                top: 20px;
                right: 20px;
                padding: 15px 20px;
                background: ${type === 'success' ? '#28a745' : '#dc3545'};
                color: white;
                border-radius: 5px;
                box-shadow: 0 4px 12px rgba(0,0,0,0.3);
                z-index: 10000;
                font-weight: bold;
                animation: slideIn 0.3s ease-out;
                max-width: 300px;
            `;
            notification.textContent = message;
            
            // Animasyon CSS'i ekle
            if (!document.getElementById('notification-style')) {
                const style = document.createElement('style');
                style.id = 'notification-style';
                style.textContent = `
                    @keyframes slideIn {
                        from {
                            transform: translateX(400px);
                            opacity: 0;
                        }
                        to {
                            transform: translateX(0);
                            opacity: 1;
                        }
                    }
                    @keyframes slideOut {
                        from {
                            transform: translateX(0);
                            opacity: 1;
                        }
                        to {
                            transform: translateX(400px);
                            opacity: 0;
                        }
                    }
                `;
                document.head.appendChild(style);
            }
            
            document.body.appendChild(notification);
            
            // 3 saniye sonra otomatik kapat
            setTimeout(() => {
                notification.style.animation = 'slideOut 0.3s ease-out';
                setTimeout(() => {
                    notification.remove();
                }, 300);
            }, 3000);
        }
        
        // Hesap kapatma
        function closeTable() {
            if (confirm('Hesap kapatılsın mı? Bu işlem geri alınamaz!')) {
                alert('Hesap kapatma özelliği yakında eklenecek');
            }
        }
        
        // Modal dışına tıklama ile kapatma
        window.onclick = function(event) {
            if (event.target.classList.contains('modal')) {
                event.target.style.display = 'none';
            }
        }
        
        // ESC tuşu ile modal kapatma
        document.addEventListener('keydown', function(event) {
            if (event.key === 'Escape') {
                closeKuverModal();
                closeNoteModal();
                closeReturnModal();
            }
        });
    </script>
</body>
</html>