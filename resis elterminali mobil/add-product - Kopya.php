<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
checkAuth();

$table_id = $_GET['table_id'] ?? 0;
$bill_no = $_GET['bill_no'] ?? 0;
$category_id = $_GET['category_id'] ?? 0;

// Masa bilgisi
$stmt = $conn->prepare("SELECT * FROM masa_tbl WHERE masa_id = ?");
$stmt->execute([$table_id]);
$masa = $stmt->fetch();

// AJAX ile ürün ekle
if (isset($_POST['ajax_add'])) {
    try {
        $conn->beginTransaction();
        
        $product_id = $_POST['product_id'];
        $quantity = floatval($_POST['quantity']);
        $price = floatval($_POST['price']);
        $portion = floatval($_POST['portion'] ?? 1);
        $note = $_POST['note'] ?? '';
        $gramaj = floatval($_POST['gramaj'] ?? 0);
        
        // Gramajlı ürünse
        if ($gramaj > 0) {
            $quantity = $gramaj;
        }
        
        // Temel tutar hesaplama
        $base_total = $price * $quantity * $portion;
        $total = $base_total;
        
        // Ana ürünü ekle
        $stmt = $conn->prepare("
            INSERT INTO sip_temp_tbl 
            (sip_temp_adisyon_no, sip_temp_stk_krt_id, sip_temp_miktar, sip_temp_tutar, 
             sip_temp_durum, sip_temp_kat_id, sip_temp_alt_id, sip_temp_alt_tip, 
             sip_temp_porsiyon_miktar, sip_temp_ek_kllnc_tnm_id, sip_temp_ek_kayit_zaman, 
             sip_temp_ozellik)
            VALUES (?, ?, ?, ?, 0, ?, 0, 0, ?, ?, GETDATE(), ?)
        ");
        $stmt->execute([$bill_no, $product_id, $quantity, $base_total, $category_id, $portion, $_SESSION['user_id'], $note]);
        
        // Son eklenen ID'yi al - SQL Server için doğru syntax
        $stmt = $conn->query("SELECT @@IDENTITY as id");
        $result = $stmt->fetch();
        $sip_temp_id = $result['id'];
        
        // Ekstra özellikleri ekle (fiyatsız) - Örnek: Şekersiz, Soğansız vs.
        if (isset($_POST['ekstra_ozellik']) && is_array($_POST['ekstra_ozellik'])) {
            foreach ($_POST['ekstra_ozellik'] as $ozellik_id) {
                $stmt = $conn->prepare("
                    INSERT INTO ekstra_ekle_tbl 
                    (ekstra_ekle_sip_temp_id, ekstra_ekle_adisyon_no, ekstra_ekle_stk_krt_id, 
                     ekstra_ekle_ozellik_id, ekstra_ekle_ek_kllnc_tnm_id, 
                     ekstra_ekle_ek_kayit_zaman)
                    VALUES (?, ?, ?, ?, ?, GETDATE())
                ");
                $stmt->execute([$sip_temp_id, $bill_no, $product_id, $ozellik_id, $_SESSION['user_id']]);
            }
        }
        
        // Ekstra malzemeleri ekle (fiyatlı) - Örnek: Ekstra shot, süt vs.
        $ekstra_toplam = 0;
        if (isset($_POST['ekstra_malzeme']) && is_array($_POST['ekstra_malzeme'])) {
            foreach ($_POST['ekstra_malzeme'] as $malzeme) {
                $parts = explode('|', $malzeme);
                if (count($parts) >= 5) {
                    $mlzm_id = $parts[0];
                    $miktar = floatval($parts[1]);
                    $birim = $parts[2];
                    $ek_fiyat = floatval($parts[3]);
                    $kampanya = isset($parts[4]) ? $parts[4] : 0;
                    
                    // Ekstra malzeme fiyatını quantity ile çarp
                    $malzeme_toplam_fiyat = $ek_fiyat * $quantity * $portion;
                    
                    $stmt = $conn->prepare("
                        INSERT INTO ekstra_mlzm_ekle_tbl 
                        (ekstra_mlzm_ekle_stk_krt_id, ekstra_mlzm_ekle_mlzm_id, ekstra_mlzm_ekle_miktar,
                         ekstra_mlzm_ekle_birim_ad, ekstra_mlzm_ekle_ek_fiyat, ekstra_mlzm_ekle_sip_temp_id,
                         ekstra_mlzm_ekle_adsyon_no, ekstra_mlzm_ekle_ek_kllnc_tnm_id, ekstra_mlzm_ekle_ek_kayit_zaman,
                         ekstra_mlzm_ekle_kampanya)
                        VALUES (?, ?, ?, ?, ?, ?, ?, ?, GETDATE(), ?)
                    ");
                    $stmt->execute([$product_id, $mlzm_id, $miktar, $birim, $malzeme_toplam_fiyat, 
                                   $sip_temp_id, $bill_no, $_SESSION['user_id'], $kampanya]);
                    
                    // Toplam ekstra fiyatı hesapla
                    $ekstra_toplam += $malzeme_toplam_fiyat;
                }
            }
        }
        
        // Eğer ekstra fiyat varsa, tutarı güncelle
        if ($ekstra_toplam > 0) {
            $yeni_tutar = $base_total + $ekstra_toplam;
            
            $stmt = $conn->prepare("UPDATE sip_temp_tbl SET sip_temp_tutar = ? WHERE sip_temp_id = ?");
            $stmt->execute([$yeni_tutar, $sip_temp_id]);
            
            $total = $yeni_tutar;
        }
        
        // Adisyon toplamını güncelle
        $stmt = $conn->prepare("UPDATE sip_detay_tbl SET sip_detay_tutar = sip_detay_tutar + ? WHERE sip_detay_adisyon_no = ?");
        $stmt->execute([$total, $bill_no]);
        
        // Giriş durumunu güncelle
        $stmt = $conn->prepare("UPDATE sip_detay_tbl SET sip_detay_giris = 2 WHERE sip_detay_giris = 3 AND sip_detay_adisyon_no = ?");
        $stmt->execute([$bill_no]);
        
        $conn->commit();
        echo json_encode(['success' => true]);
        
    } catch (Exception $e) {
        $conn->rollBack();
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
    exit;
}

// Ürün sil
if (isset($_POST['delete_item'])) {
    try {
        $conn->beginTransaction();
        
        $item_id = $_POST['item_id'];
        
        // Tutarı al
        $stmt = $conn->prepare("SELECT sip_temp_tutar, sip_temp_adisyon_no FROM sip_temp_tbl WHERE sip_temp_id = ?");
        $stmt->execute([$item_id]);
        $item = $stmt->fetch();
        
        if ($item) {
            // Adisyon toplamından düş
            $stmt = $conn->prepare("UPDATE sip_detay_tbl SET sip_detay_tutar = sip_detay_tutar - ? WHERE sip_detay_adisyon_no = ?");
            $stmt->execute([$item['sip_temp_tutar'], $item['sip_temp_adisyon_no']]);
            
            // İlişkili ekstraları sil
            $stmt = $conn->prepare("DELETE FROM ekstra_ekle_tbl WHERE ekstra_ekle_sip_temp_id = ?");
            $stmt->execute([$item_id]);
            
            $stmt = $conn->prepare("DELETE FROM ekstra_mlzm_ekle_tbl WHERE ekstra_mlzm_ekle_sip_temp_id = ?");
            $stmt->execute([$item_id]);
            
            // Ürünü sil
            $stmt = $conn->prepare("DELETE FROM sip_temp_tbl WHERE sip_temp_id = ?");
            $stmt->execute([$item_id]);
        }
        
        $conn->commit();
        echo json_encode(['success' => true]);
        
    } catch (Exception $e) {
        $conn->rollBack();
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
    exit;
}

// Kategoriler
$stmt = $conn->query("SELECT * FROM kategori WHERE Kategori_Grub = 5 ORDER BY Kategori_sira");
$categories = $stmt->fetchAll();

if ($category_id == 0 && count($categories) > 0) {
    $category_id = $categories[0]['Kategori_id'];
}

// Ürünler
$products = [];
if ($category_id > 0) {
    $stmt = $conn->prepare("
        SELECT s.*, t.tbl_kategori_urun_sira_no 
        FROM stk_krt_tbl s
        JOIN tbl_kategori_urun t ON s.stk_krt_id = t.tbl_kategori_urun_urun_id
        WHERE t.tbl_kategori_urun_kat_id = ? AND s.stk_krt_durum = 1
        ORDER BY t.tbl_kategori_urun_sira_no
    ");
    $stmt->execute([$category_id]);
    $products = $stmt->fetchAll();
}

// Sepetteki ürünler - Ekstra özellikler ile birlikte
$stmt = $conn->prepare("
    SELECT st.*, sk.stk_krt_ad,
           (SELECT COUNT(*) FROM ekstra_ekle_tbl WHERE ekstra_ekle_sip_temp_id = st.sip_temp_id) as ozellik_sayisi,
           (SELECT COUNT(*) FROM ekstra_mlzm_ekle_tbl WHERE ekstra_mlzm_ekle_sip_temp_id = st.sip_temp_id) as malzeme_sayisi
    FROM sip_temp_tbl st
    JOIN stk_krt_tbl sk ON st.sip_temp_stk_krt_id = sk.stk_krt_id
    WHERE st.sip_temp_adisyon_no = ? AND st.sip_temp_alt_tip = 0 AND st.sip_temp_durum = 0
    ORDER BY st.sip_temp_id DESC
");
$stmt->execute([$bill_no]);
$cart_items = $stmt->fetchAll();

$total_amount = array_sum(array_column($cart_items, 'sip_temp_tutar'));
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
    <title>Ürün Ekle - <?= htmlspecialchars($masa['masa_ad']) ?></title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            -webkit-tap-highlight-color: transparent;
        }
        
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Arial, sans-serif;
            background: #f5f5f5;
        }
        
        .header {
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            background: white;
            padding: 10px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            z-index: 100;
        }
        
        .header h3 {
            font-size: 16px;
            color: #333;
        }
        
        .back-btn {
            background: #6c757d;
            color: white;
            padding: 8px 15px;
            text-decoration: none;
            border-radius: 5px;
            font-size: 14px;
        }
        
        .categories {
            position: fixed;
            top: 50px;
            left: 0;
            right: 0;
            background: white;
            display: flex;
            overflow-x: auto;
            padding: 10px;
            gap: 10px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
            z-index: 99;
            -webkit-overflow-scrolling: touch;
        }
        
        .category-btn {
            background: #e9ecef;
            color: #333;
            padding: 10px 20px;
            border-radius: 20px;
            text-decoration: none;
            white-space: nowrap;
            font-size: 14px;
            flex-shrink: 0;
        }
        
        .category-btn.active {
            background: #007bff;
            color: white;
        }
        
        .content {
            margin-top: 100px;
            margin-bottom: 120px;
            padding: 10px;
        }
        
        .products {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(100px, 1fr));
            gap: 10px;
        }
        
        .product {
            background: white;
            padding: 10px;
            border-radius: 8px;
            text-align: center;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            cursor: pointer;
            position: relative;
        }
        
        .product:active {
            transform: scale(0.95);
        }
        
        .product-name {
            font-size: 12px;
            color: #333;
            margin-bottom: 5px;
            min-height: 30px;
        }
        
        .product-price {
            font-size: 14px;
            font-weight: bold;
            color: #28a745;
        }
        
        .product-gramaj {
            position: absolute;
            top: 5px;
            right: 5px;
            background: #ff6b6b;
            color: white;
            font-size: 10px;
            padding: 2px 5px;
            border-radius: 3px;
        }
        
        .bottom-bar {
            position: fixed;
            bottom: 0;
            left: 0;
            right: 0;
            background: white;
            padding: 10px;
            box-shadow: 0 -2px 10px rgba(0,0,0,0.1);
            z-index: 100;
        }
        
        .cart-info {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
        }
        
        .cart-count {
            font-size: 14px;
            color: #666;
        }
        
        .cart-total {
            font-size: 18px;
            font-weight: bold;
            color: #333;
        }
        
        .bottom-buttons {
            display: grid;
            grid-template-columns: 1fr 2fr;
            gap: 10px;
        }
        
        .btn {
            padding: 12px;
            border: none;
            border-radius: 5px;
            font-size: 14px;
            font-weight: bold;
            text-align: center;
            text-decoration: none;
            color: white;
            cursor: pointer;
        }
        
        .btn-cart {
            background: #17a2b8;
        }
        
        .btn-send {
            background: #28a745;
        }
        
        .btn:disabled {
            opacity: 0.5;
        }
        
        .cart-modal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(0,0,0,0.5);
            z-index: 200;
        }
        
        .cart-modal.active {
            display: block;
        }
        
        .cart-content {
            position: fixed;
            bottom: 0;
            left: 0;
            right: 0;
            background: white;
            border-radius: 15px 15px 0 0;
            max-height: 70vh;
            display: flex;
            flex-direction: column;
        }
        
        .cart-header {
            padding: 15px;
            border-bottom: 1px solid #dee2e6;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        
        .cart-header h4 {
            margin: 0;
            font-size: 18px;
        }
        
        .close-cart {
            font-size: 24px;
            cursor: pointer;
            color: #999;
        }
        
        .cart-items {
            flex: 1;
            overflow-y: auto;
            padding: 10px;
        }
        
        .cart-item {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 10px;
            background: #f8f9fa;
            border-radius: 5px;
            margin-bottom: 10px;
        }
        
        .item-info {
            flex: 1;
        }
        
        .item-name {
            font-size: 14px;
            font-weight: 500;
        }
        
        .item-qty {
            font-size: 12px;
            color: #666;
        }
        
        .item-extras {
            font-size: 11px;
            color: #28a745;
            margin-top: 2px;
        }
        
        .item-note {
            font-size: 11px;
            color: #007bff;
            font-style: italic;
            margin-top: 2px;
        }
        
        .item-price {
            font-weight: bold;
            color: #28a745;
            margin-right: 10px;
        }
        
        .item-delete {
            background: #dc3545;
            color: white;
            border: none;
            width: 30px;
            height: 30px;
            border-radius: 50%;
            font-size: 18px;
            cursor: pointer;
        }
        
        .qty-modal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(0,0,0,0.5);
            z-index: 300;
            align-items: center;
            justify-content: center;
        }
        
        .qty-modal.active {
            display: flex;
        }
        
        .qty-content {
            background: white;
            padding: 20px;
            border-radius: 10px;
            width: 90%;
            max-width: 400px;
            max-height: 90vh;
            overflow-y: auto;
        }
        
        .qty-header {
            margin-bottom: 15px;
        }
        
        .qty-header h4 {
            margin: 0;
            font-size: 16px;
        }
        
        /* Akıllı Miktar Girişi */
        .qty-display {
            background: #333;
            color: #0f0;
            font-size: 28px;
            padding: 15px;
            text-align: right;
            border-radius: 10px;
            margin-bottom: 15px;
            font-family: 'Courier New', monospace;
            min-height: 50px;
        }
        
        .numpad {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 10px;
            margin-bottom: 15px;
        }
        
        .numpad-btn {
            padding: 20px;
            font-size: 20px;
            background: white;
            border: 2px solid #ddd;
            border-radius: 10px;
            cursor: pointer;
            font-weight: bold;
        }
        
        .numpad-btn:hover {
            background: #007bff;
            color: white;
            border-color: #007bff;
        }
        
        .numpad-btn.zero {
            grid-column: span 2;
        }
        
        .numpad-btn.delete {
            background: #ff9999;
            color: white;
        }
        
        .numpad-btn.clear {
            background: #ffa500;
            color: white;
        }
        
        /* Gramaj Girişi */
        .gram-quick-buttons {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 8px;
            margin-bottom: 15px;
        }
        
        .gram-btn {
            padding: 12px;
            background: #e0e0e0;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            font-weight: 600;
        }
        
        .gram-btn:hover {
            background: #28a745;
            color: white;
        }
        
        .qty-actions {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
        }
        
        .summary-box {
            margin-bottom: 15px;
            padding: 10px;
            border: 1px solid #28a745;
            background: #d4edda;
            border-radius: 5px;
            display: none;
        }
        
        .summary-box.active {
            display: block;
        }
        
        .summary-item {
            color: #155724;
            font-size: 13px;
            margin-bottom: 5px;
        }
        
        .summary-price {
            color: #155724;
            font-weight: bold;
            padding-top: 5px;
            margin-top: 5px;
            border-top: 1px solid #28a745;
        }
        
        .error-message {
            background: #f8d7da;
            color: #721c24;
            padding: 10px;
            border-radius: 5px;
            margin-bottom: 10px;
            display: none;
        }
    </style>
</head>
<body>
    <div class="header">
        <a href="table-detail.php?table_id=<?= $table_id ?>&bill_no=<?= $bill_no ?>" class="back-btn">← Geri</a>
        <h3><?= htmlspecialchars($masa['masa_ad']) ?></h3>
    </div>
    
    <div class="categories">
        <?php foreach($categories as $cat): ?>
            <a href="?table_id=<?= $table_id ?>&bill_no=<?= $bill_no ?>&category_id=<?= $cat['Kategori_id'] ?>" 
               class="category-btn <?= $category_id == $cat['Kategori_id'] ? 'active' : '' ?>">
                <?= htmlspecialchars($cat['Kategori_Ad']) ?>
            </a>
        <?php endforeach; ?>
    </div>
    
    <div class="content">
        <div class="products">
            <?php foreach($products as $product): ?>
                <div class="product" onclick="showQtyModal(<?= $product['stk_krt_id'] ?>, '<?= htmlspecialchars(addslashes($product['stk_krt_ad'])) ?>', <?= $product['stk_krt_satis_fiyat_1'] ?>, '<?= $product['stk_krt_satis_tur'] ?>')">
                    <?php if($product['stk_krt_satis_tur'] == '1'): ?>
                        <span class="product-gramaj">GRAMAJ</span>
                    <?php endif; ?>
                    <div class="product-name"><?= htmlspecialchars($product['stk_krt_ad']) ?></div>
                    <div class="product-price">₺<?= number_format($product['stk_krt_satis_fiyat_1'], 2) ?></div>
                </div>
            <?php endforeach; ?>
        </div>
    </div>
    
    <div class="bottom-bar">
        <div class="cart-info">
            <span class="cart-count">Sepet: <?= count($cart_items) ?> ürün</span>
            <span class="cart-total">₺<?= number_format($total_amount, 2) ?></span>
        </div>
        <div class="bottom-buttons">
            <button class="btn btn-cart" onclick="showCart()">Sepet</button>
            <?php if(count($cart_items) > 0): ?>
                <a href="send-order.php?bill_no=<?= $bill_no ?>&table_id=<?= $table_id ?>" class="btn btn-send">Gönder</a>
            <?php else: ?>
                <button class="btn btn-send" disabled>Gönder</button>
            <?php endif; ?>
        </div>
    </div>
    
    <div class="cart-modal" id="cartModal">
        <div class="cart-content">
            <div class="cart-header">
                <h4>Sepet</h4>
                <span class="close-cart" onclick="hideCart()">×</span>
            </div>
            <div class="cart-items">
                <?php foreach($cart_items as $item): ?>
                    <div class="cart-item">
                        <div class="item-info">
                            <div class="item-name"><?= htmlspecialchars($item['stk_krt_ad']) ?></div>
                            <div class="item-qty">
                                <?php if($item['sip_temp_miktar'] > 100): ?>
                                    <?= number_format($item['sip_temp_miktar'], 0) ?> gram
                                <?php else: ?>
                                    <?= number_format($item['sip_temp_miktar'], 0) ?> adet
                                <?php endif; ?>
                                × <?= number_format($item['sip_temp_porsiyon_miktar'], 1) ?> porsiyon
                            </div>
                            <?php if($item['ozellik_sayisi'] > 0 || $item['malzeme_sayisi'] > 0): ?>
                                <div class="item-extras">
                                    <?php if($item['ozellik_sayisi'] > 0): ?>
                                        ✓ <?= $item['ozellik_sayisi'] ?> özellik
                                    <?php endif; ?>
                                    <?php if($item['malzeme_sayisi'] > 0): ?>
                                        ✓ <?= $item['malzeme_sayisi'] ?> ekstra
                                    <?php endif; ?>
                                </div>
                            <?php endif; ?>
                            <?php if(!empty($item['sip_temp_ozellik'])): ?>
                                <div class="item-note">📝 <?= htmlspecialchars($item['sip_temp_ozellik']) ?></div>
                            <?php endif; ?>
                        </div>
                        <div class="item-price">₺<?= number_format($item['sip_temp_tutar'], 2) ?></div>
                        <button class="item-delete" onclick="deleteItem(<?= $item['sip_temp_id'] ?>)">×</button>
                    </div>
                <?php endforeach; ?>
            </div>
        </div>
    </div>
    
    <div class="qty-modal" id="qtyModal">
        <div class="qty-content">
            <div class="qty-header">
                <h4 id="productName"></h4>
            </div>
            
            <div class="error-message" id="errorMessage"></div>
            
            <!-- ADET GİRİŞİ - Akıllı Numpad -->
            <div id="adetSection" style="margin-bottom: 15px;">
                <label style="font-size: 14px; color: #666; font-weight: bold;">MİKTAR</label>
                <div class="qty-display" id="qtyDisplay">1</div>
                <div class="numpad">
                    <button type="button" class="numpad-btn" onclick="addNumber('1')">1</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('2')">2</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('3')">3</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('4')">4</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('5')">5</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('6')">6</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('7')">7</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('8')">8</button>
                    <button type="button" class="numpad-btn" onclick="addNumber('9')">9</button>
                    <button type="button" class="numpad-btn delete" onclick="deleteLastDigit()">⌫</button>
                    <button type="button" class="numpad-btn zero" onclick="addNumber('0')">0</button>
                    <button type="button" class="numpad-btn clear" onclick="clearInput()">C</button>
                </div>
            </div>
            
            <!-- GRAMAJ GİRİŞİ -->
            <div id="gramajSection" style="margin-bottom: 15px; display:none;">
                <label style="font-size: 14px; color: #666; font-weight: bold;">GRAMAJ</label>
                <div class="gram-quick-buttons">
                    <button type="button" class="gram-btn" onclick="setGram('100')">100g</button>
                    <button type="button" class="gram-btn" onclick="setGram('150')">150g</button>
                    <button type="button" class="gram-btn" onclick="setGram('200')">200g</button>
                    <button type="button" class="gram-btn" onclick="setGram('250')">250g</button>
                    <button type="button" class="gram-btn" onclick="setGram('500')">500g</button>
                    <button type="button" class="gram-btn" onclick="setGram('1000')">1kg</button>
                </div>
                <div class="qty-display" id="gramDisplay">0</div>
                <div class="numpad">
                    <button type="button" class="numpad-btn" onclick="addGramNumber('1')">1</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('2')">2</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('3')">3</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('4')">4</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('5')">5</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('6')">6</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('7')">7</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('8')">8</button>
                    <button type="button" class="numpad-btn" onclick="addGramNumber('9')">9</button>
                    <button type="button" class="numpad-btn delete" onclick="deleteGramDigit()">⌫</button>
                    <button type="button" class="numpad-btn zero" onclick="addGramNumber('0')">0</button>
                    <button type="button" class="numpad-btn clear" onclick="clearGram()">C</button>
                </div>
            </div>
            
            <div id="ekstraOzellikler" style="margin-bottom: 15px; display: none;">
                <label style="font-size: 14px; color: #666; font-weight: bold;">EKSTRA ÖZELLİKLER</label>
                <div id="ozellikList" style="border: 1px solid #dee2e6; border-radius: 5px; padding: 10px; max-height: 120px; overflow-y: auto;">
                </div>
            </div>
            
            <div id="ekstraMalzemeler" style="margin-bottom: 15px; display: none;">
                <label style="font-size: 14px; color: #666; font-weight: bold;">EKSTRA MALZEMELER</label>
                <div id="malzemeList" style="border: 1px solid #dee2e6; border-radius: 5px; padding: 10px; max-height: 120px; overflow-y: auto;">
                </div>
            </div>
            
            <div style="margin-bottom: 15px;">
                <label style="font-size: 14px; color: #666; font-weight: bold;">NOT</label>
                <textarea id="productNote" style="width: 100%; padding: 10px; border: 1px solid #dee2e6; border-radius: 5px; resize: vertical; min-height: 60px;" placeholder="Özel notunuz..."></textarea>
            </div>
            
            <div id="selectedSummary" class="summary-box">
                <div id="selectedOzellikler" class="summary-item"></div>
                <div id="selectedMalzemeler" class="summary-item"></div>
                <div id="totalExtraPrice" class="summary-price"></div>
            </div>
            
            <div class="qty-actions">
                <button class="btn" style="background:#6c757d" onclick="hideQtyModal()">İptal</button>
                <button class="btn" style="background:#28a745" onclick="addToCart()">Sepete Ekle</button>
            </div>
        </div>
    </div>
    
    <script>
        let selectedProduct = null;
        let currentQtyValue = '1';
        let currentGramValue = '0';
        let isFirstQtyInput = true;
        let isFirstGramInput = true;
        
        function showCart() {
            document.getElementById('cartModal').classList.add('active');
        }
        
        function hideCart() {
            document.getElementById('cartModal').classList.remove('active');
        }
        
        function showError(message) {
            const errorDiv = document.getElementById('errorMessage');
            errorDiv.textContent = message;
            errorDiv.style.display = 'block';
            setTimeout(() => {
                errorDiv.style.display = 'none';
            }, 3000);
        }
        
        function showQtyModal(id, name, price, type) {
            selectedProduct = {id: id, name: name, price: price, type: type};
            currentQtyValue = '1';
            currentGramValue = '0';
            isFirstQtyInput = true;
            isFirstGramInput = true;
            
            document.getElementById('productName').textContent = name;
            document.getElementById('qtyDisplay').textContent = '1';
            document.getElementById('gramDisplay').textContent = '0';
            document.getElementById('productNote').value = '';
            document.getElementById('selectedSummary').classList.remove('active');
            document.getElementById('errorMessage').style.display = 'none';
            
            // Gramajlı ürün kontrolü
            if (type === '1' || type === 1) {
                document.getElementById('adetSection').style.display = 'none';
                document.getElementById('gramajSection').style.display = 'block';
            } else {
                document.getElementById('adetSection').style.display = 'block';
                document.getElementById('gramajSection').style.display = 'none';
            }
            
            // Ürüne tanımlı özellikleri yükle  
            loadUrunOzellikleri(id);
            
            // Ekstra malzemeleri yükle
            loadMalzemeler(id);
            
            document.getElementById('qtyModal').classList.add('active');
        }
        
        // Adet için akıllı numpad
        function addNumber(num) {
            if (isFirstQtyInput && currentQtyValue === '1' && num !== '0') {
                currentQtyValue = num;
                isFirstQtyInput = false;
            } else if (currentQtyValue === '0') {
                currentQtyValue = num;
            } else if (currentQtyValue.length < 3) {
                currentQtyValue += num;
                isFirstQtyInput = false;
            }
            document.getElementById('qtyDisplay').textContent = currentQtyValue;
            updateSummary();
        }
        
        function deleteLastDigit() {
            if (currentQtyValue.length > 1) {
                currentQtyValue = currentQtyValue.slice(0, -1);
            } else {
                currentQtyValue = '1';
                isFirstQtyInput = true;
            }
            document.getElementById('qtyDisplay').textContent = currentQtyValue;
            updateSummary();
        }
        
        function clearInput() {
            currentQtyValue = '1';
            isFirstQtyInput = true;
            document.getElementById('qtyDisplay').textContent = currentQtyValue;
            updateSummary();
        }
        
        // Gramaj fonksiyonları
        function setGram(value) {
            currentGramValue = value;
            document.getElementById('gramDisplay').textContent = value;
            updateSummary();
        }
        
        function addGramNumber(num) {
            if (isFirstGramInput && currentGramValue === '0') {
                currentGramValue = num;
                isFirstGramInput = false;
            } else if (currentGramValue.length < 4) {
                currentGramValue += num;
                isFirstGramInput = false;
            }
            document.getElementById('gramDisplay').textContent = currentGramValue;
            updateSummary();
        }
        
        function deleteGramDigit() {
            if (currentGramValue.length > 1) {
                currentGramValue = currentGramValue.slice(0, -1);
            } else {
                currentGramValue = '0';
                isFirstGramInput = true;
            }
            document.getElementById('gramDisplay').textContent = currentGramValue;
            updateSummary();
        }
        
        function clearGram() {
            currentGramValue = '0';
            isFirstGramInput = true;
            document.getElementById('gramDisplay').textContent = currentGramValue;
            updateSummary();
        }
        
        function loadUrunOzellikleri(productId) {
            fetch('get-urun-ozellikleri.php?product_id=' + productId)
                .then(response => response.json())
                .then(data => {
                    const container = document.getElementById('ozellikList');
                    if (data.length > 0) {
                        document.getElementById('ekstraOzellikler').style.display = 'block';
                        container.innerHTML = '';
                        
                        data.forEach(ozellik => {
                            const label = document.createElement('label');
                            label.style.cssText = 'display: block; margin-bottom: 8px; padding: 5px; background: #f8f9fa; border-radius: 3px; cursor: pointer;';
                            
                            const checkbox = document.createElement('input');
                            checkbox.type = 'checkbox';
                            checkbox.className = 'ekstra-ozellik';
                            checkbox.style.marginRight = '8px';
                            checkbox.value = ozellik.tbl_ekstra_urun_ozellik_id;
                            checkbox.dataset.name = ozellik.tbl_ekstra_urun_ozellik_ad;
                            checkbox.addEventListener('change', updateSummary);
                            
                            label.appendChild(checkbox);
                            label.innerHTML += ozellik.tbl_ekstra_urun_ozellik_ad;
                            
                            container.appendChild(label);
                        });
                    } else {
                        document.getElementById('ekstraOzellikler').style.display = 'none';
                    }
                })
                .catch(error => {
                    console.error('Özellikler yüklenemedi:', error);
                    document.getElementById('ekstraOzellikler').style.display = 'none';
                });
        }
        
        function loadMalzemeler(productId) {
            fetch('get-ekstra-malzemeler.php?product_id=' + productId)
                .then(response => response.json())
                .then(data => {
                    const container = document.getElementById('malzemeList');
                    if (data.length > 0) {
                        document.getElementById('ekstraMalzemeler').style.display = 'block';
                        container.innerHTML = '';
                        
                        data.forEach(malzeme => {
                            const label = document.createElement('label');
                            label.style.cssText = 'display: block; margin-bottom: 8px; padding: 5px; background: #f8f9fa; border-radius: 3px; cursor: pointer;';
                            
                            const checkbox = document.createElement('input');
                            checkbox.type = 'checkbox';
                            checkbox.className = 'ekstra-malzeme';
                            checkbox.style.marginRight = '8px';
                            checkbox.value = `${malzeme.ekstra_urun_mlzm_mlzm_id}|${malzeme.ekstra_urun_mlzm_miktar}|${malzeme.ekstra_urun_mlzm_birim_ad}|${malzeme.ekstra_urun_mlzm_ek_fiyat}|${malzeme.ekstra_urun_mlzm_kampanya || 0}`;
                            checkbox.dataset.name = malzeme.malzeme_ad;
                            checkbox.dataset.price = malzeme.ekstra_urun_mlzm_ek_fiyat;
                            checkbox.addEventListener('change', updateSummary);
                            
                            const priceText = parseFloat(malzeme.ekstra_urun_mlzm_ek_fiyat) > 0 
                                ? ` <span style="color: #28a745; font-weight: bold;">+₺${parseFloat(malzeme.ekstra_urun_mlzm_ek_fiyat).toFixed(2)}</span>`
                                : '';
                            
                            label.appendChild(checkbox);
                            label.innerHTML += malzeme.malzeme_ad + priceText;
                            
                            container.appendChild(label);
                        });
                    } else {
                        document.getElementById('ekstraMalzemeler').style.display = 'none';
                    }
                })
                .catch(error => {
                    console.error('Malzemeler yüklenemedi:', error);
                    document.getElementById('ekstraMalzemeler').style.display = 'none';
                });
        }
        
        function updateSummary() {
            const selectedOzellikler = [];
            const selectedMalzemeler = [];
            let totalExtraPrice = 0;
            
            document.querySelectorAll('.ekstra-ozellik:checked').forEach(cb => {
                selectedOzellikler.push(cb.dataset.name);
            });
            
            document.querySelectorAll('.ekstra-malzeme:checked').forEach(cb => {
                const name = cb.dataset.name;
                const price = parseFloat(cb.dataset.price) || 0;
                
                if (price > 0) {
                    selectedMalzemeler.push(`${name} (+₺${price.toFixed(2)})`);
                    totalExtraPrice += price;
                } else {
                    selectedMalzemeler.push(name);
                }
            });
            
            const summaryDiv = document.getElementById('selectedSummary');
            const ozelliklerDiv = document.getElementById('selectedOzellikler');
            const malzemelerDiv = document.getElementById('selectedMalzemeler');
            const priceDiv = document.getElementById('totalExtraPrice');
            
            if (selectedOzellikler.length > 0 || selectedMalzemeler.length > 0) {
                summaryDiv.classList.add('active');
                
                if (selectedOzellikler.length > 0) {
                    ozelliklerDiv.innerHTML = '<strong>Özellikler:</strong> ' + selectedOzellikler.join(', ');
                    ozelliklerDiv.style.display = 'block';
                } else {
                    ozelliklerDiv.style.display = 'none';
                }
                
                if (selectedMalzemeler.length > 0) {
                    malzemelerDiv.innerHTML = '<strong>Malzemeler:</strong> ' + selectedMalzemeler.join(', ');
                    malzemelerDiv.style.display = 'block';
                } else {
                    malzemelerDiv.style.display = 'none';
                }
                
                if (totalExtraPrice > 0) {
                    let selectedQty = parseInt(currentQtyValue) || 1;
                    
                    // Gramajlı ürün için miktar hesaplama
                    if (selectedProduct && (selectedProduct.type === '1' || selectedProduct.type === 1)) {
                        if (currentGramValue !== '0' && currentGramValue !== '') {
                            selectedQty = parseInt(currentGramValue) || 0;
                        }
                    }
                    
                    const totalWithQty = totalExtraPrice * selectedQty;
                    priceDiv.innerHTML = `Ekstra Ücret: +₺${totalWithQty.toFixed(2)}`;
                    priceDiv.style.display = 'block';
                } else {
                    priceDiv.style.display = 'none';
                }
            } else {
                summaryDiv.classList.remove('active');
            }
        }
        
        function hideQtyModal() {
            document.getElementById('qtyModal').classList.remove('active');
            selectedProduct = null;
        }
        
        function addToCart() {
            if (selectedProduct) {
                // Gramajlı ürün kontrolü
                if ((selectedProduct.type === '1' || selectedProduct.type === 1) && (currentGramValue === '0' || currentGramValue === '')) {
                    showError('Lütfen gramaj seçiniz!');
                    return;
                }
                
                const formData = new FormData();
                formData.append('ajax_add', '1');
                formData.append('product_id', selectedProduct.id);
                formData.append('quantity', currentQtyValue);
                formData.append('price', selectedProduct.price);
                formData.append('portion', '1');
                formData.append('gramaj', currentGramValue);
                formData.append('note', document.getElementById('productNote').value);
                
                document.querySelectorAll('.ekstra-ozellik:checked').forEach(cb => {
                    formData.append('ekstra_ozellik[]', cb.value);
                });
                
                document.querySelectorAll('.ekstra-malzeme:checked').forEach(cb => {
                    formData.append('ekstra_malzeme[]', cb.value);
                });
                
                fetch('', {
                    method: 'POST',
                    body: formData
                })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        hideQtyModal();
                        location.reload();
                    } else {
                        showError(data.error || 'Ürün eklenemedi!');
                    }
                })
                .catch(error => {
                    console.error('Hata:', error);
                    showError('Bir hata oluştu! Lütfen tekrar deneyiniz.');
                });
            }
        }
        
        function deleteItem(id) {
            if (confirm('Silmek istediğinize emin misiniz?')) {
                const formData = new FormData();
                formData.append('delete_item', '1');
                formData.append('item_id', id);
                
                fetch('', {
                    method: 'POST',
                    body: formData
                })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        location.reload();
                    } else {
                        showError(data.error || 'Ürün silinemedi!');
                    }
                })
                .catch(error => {
                    console.error('Hata:', error);
                    showError('Bir hata oluştu!');
                });
            }
        }
    </script>
</body>
</html>