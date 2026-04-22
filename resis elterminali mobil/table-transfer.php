<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
checkAuth();

$message = '';
$messageType = '';
$step = $_GET['step'] ?? 1;

// AJAX işlemleri
if (isset($_POST['ajax'])) {
    header('Content-Type: application/json');
    
    // Masa ürünlerini getir
    if ($_POST['ajax'] == 'get_products') {
        $adisyon_no = $_POST['adisyon_no'];
        
        $stmt = $conn->prepare("
            SELECT st.*, sk.stk_krt_ad 
            FROM sip_temp_tbl st
            JOIN stk_krt_tbl sk ON st.sip_temp_stk_krt_id = sk.stk_krt_id
            WHERE st.sip_temp_adisyon_no = ? 
   
            ORDER BY st.sip_temp_id DESC
        ");
        $stmt->execute([$adisyon_no]);
        $products = $stmt->fetchAll(PDO::FETCH_ASSOC);
        
        echo json_encode(['success' => true, 'products' => $products]);
        exit;
    }
    
    // Hesap aktarımı yap            AND st.sip_temp_alt_tip = 0 
       //     AND st.sip_temp_durum = 0
    if ($_POST['ajax'] == 'transfer') {
        $kaynak_adisyon = $_POST['kaynak_adisyon'];
        $hedef_masa_id = $_POST['hedef_masa'];
        $tur = $_POST['tur']; // 'tum' veya 'secili'
        $secili_urunler = json_decode($_POST['secili_urunler'] ?? '[]', true);
        
        try {
            $conn->beginTransaction();
            
            // Kaynak adisyon bilgilerini al
            $stmt = $conn->prepare("
                SELECT * FROM sip_detay_tbl 
                WHERE sip_detay_adisyon_no = ? AND sip_detay_masa_durum = 0
            ");
            $stmt->execute([$kaynak_adisyon]);
            $kaynak = $stmt->fetch();
            
            if (!$kaynak) {
                throw new Exception("Kaynak adisyon bulunamadı!");
            }
            
            // Hedef masa kontrolü
            $stmt = $conn->prepare("
                SELECT * FROM sip_detay_tbl 
                WHERE sip_detay_masa_id = ? AND sip_detay_masa_durum = 0
            ");
            $stmt->execute([$hedef_masa_id]);
            $hedef = $stmt->fetch();
            
            if ($tur == 'tum') {
                // TÜM HESABI AKTAR
                if ($hedef) {
                    // Hedef masa dolu - birleştir
                    $hedef_adisyon = $hedef['sip_detay_adisyon_no'];
                    
                    // Tüm ürünleri aktar
                    $stmt = $conn->prepare("
                        UPDATE sip_temp_tbl 
                        SET sip_temp_adisyon_no = ? 
                        WHERE sip_temp_adisyon_no = ?
                    ");
                    $stmt->execute([$hedef_adisyon, $kaynak_adisyon]);
                    
                    // Ekstra tabloları güncelle
                    $stmt = $conn->prepare("UPDATE ekstra_ekle_tbl SET ekstra_ekle_adisyon_no = ? WHERE ekstra_ekle_adisyon_no = ?");
                    $stmt->execute([$hedef_adisyon, $kaynak_adisyon]);
                    
                    $stmt = $conn->prepare("UPDATE ekstra_mlzm_ekle_tbl SET ekstra_mlzm_ekle_adsyon_no = ? WHERE ekstra_mlzm_ekle_adsyon_no = ?");
                    $stmt->execute([$hedef_adisyon, $kaynak_adisyon]);
                    
                    // Tutarları güncelle
                    $yeni_tutar = $hedef['sip_detay_tutar'] + $kaynak['sip_detay_tutar'];
                    $stmt = $conn->prepare("UPDATE sip_detay_tbl SET sip_detay_tutar = ? WHERE sip_detay_adisyon_no = ?");
                    $stmt->execute([$yeni_tutar, $hedef_adisyon]);
                    
                    // Kaynak adisyonu kapat
                    $stmt = $conn->prepare("
                        UPDATE sip_detay_tbl 
                        SET sip_detay_masa_durum = 1, sip_detay_kapanis_tarih = GETDATE() 
                        WHERE sip_detay_adisyon_no = ?
                    ");
                    $stmt->execute([$kaynak_adisyon]);
                    
                } else {
                    // Hedef masa boş - masayı değiştir
                    $stmt = $conn->prepare("
                        UPDATE sip_detay_tbl 
                        SET sip_detay_masa_id = ? 
                        WHERE sip_detay_adisyon_no = ?
                    ");
                    $stmt->execute([$hedef_masa_id, $kaynak_adisyon]);
                }
                
            } else {
                // SEÇİLİ ÜRÜNLERİ AKTAR
                if (empty($secili_urunler)) {
                    throw new Exception("Ürün seçilmedi!");
                }
                
                $hedef_adisyon = null;
                
                if ($hedef) {
                    // Hedef masa dolu
                    $hedef_adisyon = $hedef['sip_detay_adisyon_no'];
                } else {
                    // Hedef masa boş - yeni adisyon aç
                    $stmt = $conn->query("SELECT ISNULL(MAX(sip_detay_adisyon_no), 0) + 1 as new_no FROM sip_detay_tbl");
                    $result = $stmt->fetch();
                    $hedef_adisyon = $result['new_no'];
                    
                    $stmt = $conn->prepare("
                        INSERT INTO sip_detay_tbl 
                        (sip_detay_masa_id, sip_detay_garson_id, sip_detay_adisyon_no, 
                         sip_detay_acilis_tarih, sip_detay_masa_durum, sip_detay_kuver_adet, 
                         sip_detay_tutar, sip_detay_indirim_tutar, sip_detay_alt_adisyon, sip_detay_giris)
                        VALUES (?, ?, ?, GETDATE(), 0, 1, 0, 0, 0, 3)
                    ");
                    $stmt->execute([$hedef_masa_id, $_SESSION['user_id'], $hedef_adisyon]);
                }
                
                // Seçili ürünleri aktar
                $aktarilan_tutar = 0;
                foreach ($secili_urunler as $urun_data) {
                    $sip_temp_id = $urun_data['id'];
                    $aktarilacak_miktar = $urun_data['miktar'];
                    
                    // Ürün bilgisini al
                    $stmt = $conn->prepare("SELECT * FROM sip_temp_tbl WHERE sip_temp_id = ?");
                    $stmt->execute([$sip_temp_id]);
                    $urun = $stmt->fetch();
                    
                    if ($urun) {
                        $mevcut_miktar = floatval($urun['sip_temp_miktar']);
                        $birim_fiyat = floatval($urun['sip_temp_tutar']) / $mevcut_miktar;
                        
                        if ($aktarilacak_miktar >= $mevcut_miktar) {
                            // Tüm ürün aktarılıyor
                            $aktarilan_tutar += $urun['sip_temp_tutar'];
                            
                            // Ürünü aktar
                            $stmt = $conn->prepare("UPDATE sip_temp_tbl SET sip_temp_adisyon_no = ? WHERE sip_temp_id = ?");
                            $stmt->execute([$hedef_adisyon, $sip_temp_id]);
                            
                            // Ekstraları aktar
                            $stmt = $conn->prepare("UPDATE ekstra_ekle_tbl SET ekstra_ekle_adisyon_no = ? WHERE ekstra_ekle_sip_temp_id = ?");
                            $stmt->execute([$hedef_adisyon, $sip_temp_id]);
                            
                            $stmt = $conn->prepare("UPDATE ekstra_mlzm_ekle_tbl SET ekstra_mlzm_ekle_adsyon_no = ? WHERE ekstra_mlzm_ekle_sip_temp_id = ?");
                            $stmt->execute([$hedef_adisyon, $sip_temp_id]);
                            
                        } else {
                            // Kısmi aktarım - ürünü böl
                            $aktarilan_tutar_kismi = $birim_fiyat * $aktarilacak_miktar;
                            $aktarilan_tutar += $aktarilan_tutar_kismi;
                            
                            // Yeni ürün kaydı oluştur (hedef adisyon için)
                            $stmt = $conn->prepare("
                                INSERT INTO sip_temp_tbl 
                                (sip_temp_adisyon_no, sip_temp_stk_krt_id, sip_temp_miktar, sip_temp_tutar, 
                                 sip_temp_durum, sip_temp_kat_id, sip_temp_alt_id, sip_temp_alt_tip, 
                                 sip_temp_porsiyon_miktar, sip_temp_ek_kllnc_tnm_id, sip_temp_ek_kayit_zaman, 
                                 sip_temp_ozellik, sip_temp_alt_ad)
                                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, GETDATE(), ?, ?)
                            ");
                            $stmt->execute([
                                $hedef_adisyon,
                                $urun['sip_temp_stk_krt_id'],
                                $aktarilacak_miktar,
                                $aktarilan_tutar_kismi,
                                0, // durum
                                $urun['sip_temp_kat_id'],
                                $urun['sip_temp_alt_id'],
                                $urun['sip_temp_alt_tip'],
                                $urun['sip_temp_porsiyon_miktar'],
                                $_SESSION['user_id'],
                                $urun['sip_temp_ozellik'] ?? '',
                                $urun['sip_temp_alt_ad'] ?? ''
                            ]);
                            
                            // Kaynak üründen miktarı ve tutarı düş
                            $kalan_miktar = $mevcut_miktar - $aktarilacak_miktar;
                            $kalan_tutar = $birim_fiyat * $kalan_miktar;
                            
                            $stmt = $conn->prepare("
                                UPDATE sip_temp_tbl 
                                SET sip_temp_miktar = ?, sip_temp_tutar = ? 
                                WHERE sip_temp_id = ?
                            ");
                            $stmt->execute([$kalan_miktar, $kalan_tutar, $sip_temp_id]);
                        }
                    }
                }
                
                // Tutarları güncelle
                // Hedef adisyon
                $stmt = $conn->prepare("
                    UPDATE sip_detay_tbl 
                    SET sip_detay_tutar = sip_detay_tutar + ? 
                    WHERE sip_detay_adisyon_no = ?
                ");
                $stmt->execute([$aktarilan_tutar, $hedef_adisyon]);
                
                // Kaynak adisyon
                $stmt = $conn->prepare("
                    UPDATE sip_detay_tbl 
                    SET sip_detay_tutar = sip_detay_tutar - ? 
                    WHERE sip_detay_adisyon_no = ?
                ");
                $stmt->execute([$aktarilan_tutar, $kaynak_adisyon]);
                
                // Kaynak masada ürün kalmadıysa kapat
                $stmt = $conn->prepare("SELECT COUNT(*) as cnt FROM sip_temp_tbl WHERE sip_temp_adisyon_no = ?");
                $stmt->execute([$kaynak_adisyon]);
                $result = $stmt->fetch();
                
                if ($result['cnt'] == 0) {
                    $stmt = $conn->prepare("
                        UPDATE sip_detay_tbl 
                        SET sip_detay_masa_durum = 1, sip_detay_kapanis_tarih = GETDATE() 
                        WHERE sip_detay_adisyon_no = ?
                    ");
                    $stmt->execute([$kaynak_adisyon]);
                }
            }
            
            // Hesap aktarım logunu kaydet
            $stmt = $conn->prepare("
                INSERT INTO hsp_ktrm_tbl 
                (hsp_ktrm_tur, hsp_ktrm_tarih, hsp_ktrm_saat, hsp_ktrm_kaynak_masa_id,
                 hsp_ktrm_kaynak_adisyon_no, hsp_ktrm_hedef_masa_id, hsp_ktrm_hedef_adisyon_no,
                 hsp_ktrm_ek_kllnc_tnm_id, hsp_ktrm_ek_kayit_zaman)
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, GETDATE())
            ");
            
            $kaynak_masa_id = $kaynak['sip_detay_masa_id'];
            $stmt->execute([
                $tur == 'tum' ? '0' : '1',
                date('Y-m-d'),
                date('H:i:s'),
                $kaynak_masa_id,
                $kaynak_adisyon,
                $hedef_masa_id,
                $hedef_adisyon ?? 0,
                $_SESSION['user_id']
            ]);
            
            $conn->commit();
            echo json_encode(['success' => true, 'message' => 'Hesap başarıyla aktarıldı!']);
            
        } catch (Exception $e) {
            $conn->rollBack();
            echo json_encode(['success' => false, 'message' => $e->getMessage()]);
        }
        exit;
    }
}

// Açık masaları getir
$stmt = $conn->query("
    SELECT sd.*, m.masa_ad, k.tbl_kat_ad,
	m.masa_sirano
    FROM sip_detay_tbl sd
    JOIN masa_tbl m ON sd.sip_detay_masa_id = m.masa_id
    JOIN tbl_kat_tanim k ON m.masa_kat_id = k.tbl_kat_id
    WHERE sd.sip_detay_masa_durum = 0
    ORDER BY k.tbl_kat_ad, m.masa_sirano
");
$acik_masalar = $stmt->fetchAll();

// Tüm masaları getir (hedef için)
$stmt = $conn->query("
    SELECT m.*, k.tbl_kat_ad,
	m.masa_sirano,
           CASE WHEN sd.sip_detay_id IS NOT NULL THEN 1 ELSE 0 END as dolu
    FROM masa_tbl m
    JOIN tbl_kat_tanim k ON m.masa_kat_id = k.tbl_kat_id
    LEFT JOIN sip_detay_tbl sd ON m.masa_id = sd.sip_detay_masa_id 
                                AND sd.sip_detay_masa_durum = 0
    WHERE m.masa_durum = 1
    ORDER BY k.tbl_kat_ad, m.masa_sirano
");
$tum_masalar = $stmt->fetchAll();
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
    <meta name="mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-status-bar-style" content="black-translucent">
    <meta name="theme-color" content="#667eea">
    <link rel="manifest" href="manifest.json">
    <link rel="apple-touch-icon" href="icons/icon-192.png">
    
    <title>Hesap Aktarımı</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            -webkit-tap-highlight-color: transparent;
        }
        
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Arial, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
        }
        
        .container {
            max-width: 900px;
            margin: 0 auto;
            padding: 20px;
        }
        
        .header {
            background: white;
            padding: 15px;
            border-radius: 10px;
            margin-bottom: 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .header h2 {
            color: #333;
            font-size: 20px;
        }
        
        .back-btn {
            background: #6c757d;
            color: white;
            padding: 8px 15px;
            text-decoration: none;
            border-radius: 5px;
            font-size: 14px;
        }
        
        /* Adım göstergesi */
        .steps {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        
        .step {
            flex: 1;
            text-align: center;
            position: relative;
        }
        
        .step:not(:last-child)::after {
            content: '';
            position: absolute;
            top: 20px;
            right: -50%;
            width: 100%;
            height: 2px;
            background: #dee2e6;
            z-index: 0;
        }
        
        .step.active:not(:last-child)::after {
            background: #667eea;
        }
        
        .step-number {
            width: 40px;
            height: 40px;
            background: #dee2e6;
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-weight: bold;
            color: white;
            position: relative;
            z-index: 1;
        }
        
        .step.active .step-number {
            background: #667eea;
        }
        
        .step.completed .step-number {
            background: #28a745;
        }
        
        .step-title {
            margin-top: 10px;
            font-size: 12px;
            color: #666;
        }
        
        .card {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }
        
        .card-title {
            font-size: 18px;
            font-weight: bold;
            color: #333;
            margin-bottom: 15px;
            padding-bottom: 10px;
            border-bottom: 2px solid #f0f0f0;
        }
        
        /* Masa grid */
        .masa-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(120px, 1fr));
            gap: 15px;
            margin-top: 15px;
        }
        
        .masa-item {
            background: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            text-align: center;
            cursor: pointer;
            border: 2px solid transparent;
            transition: all 0.3s;
        }
        
        .masa-item:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
        }
        
        .masa-item.selected {
            border-color: #667eea;
            background: #e8f0fe;
        }
        
        .masa-item.dolu {
            background: #fff3cd;
            border-color: #ffc107;
        }
        
        .masa-item .masa-icon {
            font-size: 30px;
            margin-bottom: 5px;
        }
        
        .masa-item .masa-name {
            font-weight: bold;
            color: #333;
        }
        
        .masa-item .masa-info {
            font-size: 12px;
            color: #666;
            margin-top: 5px;
        }
        
        /* Aktarım türü */
        .transfer-type {
            display: flex;
            gap: 15px;
            margin: 20px 0;
        }
        
        .type-option {
            flex: 1;
            padding: 20px;
            background: #f8f9fa;
            border-radius: 8px;
            border: 2px solid transparent;
            cursor: pointer;
            text-align: center;
            transition: all 0.3s;
        }
        
        .type-option:hover {
            border-color: #667eea;
        }
        
        .type-option.selected {
            border-color: #667eea;
            background: #e8f0fe;
        }
        
        .type-option .icon {
            font-size: 30px;
            margin-bottom: 10px;
        }
        
        /* Ürün listesi */
        .product-list {
            max-height: 400px;
            overflow-y: auto;
            border: 1px solid #dee2e6;
            border-radius: 8px;
            padding: 10px;
        }
        
        .product-item {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 10px;
            background: #f8f9fa;
            border-radius: 5px;
            margin-bottom: 10px;
        }
        
        .product-item input[type="checkbox"] {
            width: 20px;
            height: 20px;
            margin-right: 10px;
        }
        
        .product-info {
            flex: 1;
        }
        
        .product-name {
            font-weight: 500;
            color: #333;
        }
        
        .product-qty {
            font-size: 12px;
            color: #666;
        }
        
        .product-price {
            font-weight: bold;
            color: #28a745;
        }
        
        /* Butonlar */
        .action-buttons {
            display: flex;
            gap: 10px;
            margin-top: 20px;
        }
        
        .btn {
            padding: 12px 20px;
            border: none;
            border-radius: 8px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: all 0.3s;
            flex: 1;
        }
        
        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }
        
        .btn-secondary {
            background: #6c757d;
            color: white;
        }
        
        .btn-success {
            background: #28a745;
            color: white;
        }
        
        .btn:disabled {
            opacity: 0.5;
            cursor: not-allowed;
        }
        
        /* Özet */
        .summary {
            background: #e8f5e9;
            padding: 15px;
            border-radius: 8px;
            margin-top: 15px;
        }
        
        .summary-item {
            display: flex;
            justify-content: space-between;
            margin-bottom: 8px;
            color: #2e7d32;
        }
        
        .summary-item:last-child {
            font-weight: bold;
            padding-top: 8px;
            border-top: 1px solid #4caf50;
        }
        
        /* Loading */
        .loading {
            text-align: center;
            padding: 40px;
        }
        
        .spinner {
            border: 4px solid #f3f3f3;
            border-top: 4px solid #667eea;
            border-radius: 50%;
            width: 40px;
            height: 40px;
            animation: spin 1s linear infinite;
            margin: 0 auto 20px;
        }
        
        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }
        
        /* Alert */
        .alert {
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        
        .alert-success {
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        
        .alert-error {
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
        
        .alert-warning {
            background: #fff3cd;
            color: #856404;
            border: 1px solid #ffeaa7;
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <a href="index.php" class="back-btn">← Geri</a>
            <h2>Hesap Aktarımı</h2>
        </div>
        
        <!-- Adım göstergesi -->
        <div class="steps">
            <div class="step active" id="step1">
                <div class="step-number">1</div>
                <div class="step-title">Kaynak Masa</div>
            </div>
            <div class="step" id="step2">
                <div class="step-number">2</div>
                <div class="step-title">Aktarım Türü</div>
            </div>
            <div class="step" id="step3">
                <div class="step-number">3</div>
                <div class="step-title">Hedef Masa</div>
            </div>
            <div class="step" id="step4">
                <div class="step-number">4</div>
                <div class="step-title">Onay</div>
            </div>
        </div>
        
        <!-- Step 1: Kaynak Masa Seçimi -->
        <div class="card" id="step1-content">
            <div class="card-title">📍 Kaynak Masa Seçin</div>
            
            <?php if (empty($acik_masalar)): ?>
                <div class="alert alert-warning">
                    ⚠️ Açık masa bulunmamaktadır.
                </div>
            <?php else: ?>
                <div class="masa-grid">
                    <?php foreach ($acik_masalar as $masa): ?>
                        <div class="masa-item dolu" 
                             onclick="selectKaynakMasa(<?= $masa['sip_detay_masa_id'] ?>, '<?= htmlspecialchars($masa['masa_ad']) ?>', <?= $masa['sip_detay_adisyon_no'] ?>, <?= $masa['sip_detay_tutar'] ?>)">
                            <div class="masa-icon">🍽️</div>
                            <div class="masa-name"><?= htmlspecialchars($masa['masa_ad']) ?></div>
                            <div class="masa-info">
                                <?= htmlspecialchars($masa['tbl_kat_ad']) ?><br>
                                ₺<?= number_format($masa['sip_detay_tutar'], 2) ?>
                            </div>
                        </div>
                    <?php endforeach; ?>
                </div>
            <?php endif; ?>
        </div>
        
        <!-- Step 2: Aktarım Türü -->
        <div class="card" id="step2-content" style="display:none;">
            <div class="card-title">📋 Aktarım Türü Seçin</div>
            
            <div class="transfer-type">
                <div class="type-option" onclick="selectTransferType('tum')">
                    <div class="icon">📦</div>
                    <div>Tüm Hesabı Aktar</div>
                    <small>Masadaki tüm siparişler aktarılır</small>
                </div>
                <div class="type-option" onclick="selectTransferType('secili')">
                    <div class="icon">✅</div>
                    <div>Seçili Ürünleri Aktar</div>
                    <small>İstediğiniz ürünleri seçin</small>
                </div>
            </div>
            
            <div id="product-selection" style="display:none;">
                <h4 style="margin-top:20px;">Aktarılacak Ürünleri Seçin:</h4>
                <div class="product-list" id="product-list">
                    <!-- Ürünler AJAX ile yüklenecek -->
                </div>
                <div class="summary" id="selection-summary" style="display:none;">
                    <div class="summary-item">
                        <span>Seçili Ürün:</span>
                        <span id="selected-count">0</span>
                    </div>
                    <div class="summary-item">
                        <span>Toplam Tutar:</span>
                        <span id="selected-total">₺0.00</span>
                    </div>
                </div>
            </div>
            
            <div class="action-buttons">
                <button class="btn btn-secondary" onclick="goToStep(1)">Geri</button>
                <button class="btn btn-primary" onclick="goToStep(3)" id="step2-next" disabled>İleri</button>
            </div>
        </div>
        
        <!-- Step 3: Hedef Masa Seçimi -->
        <div class="card" id="step3-content" style="display:none;">
            <div class="card-title">🎯 Hedef Masa Seçin</div>
            
            <div class="masa-grid">
                <?php foreach ($tum_masalar as $masa): ?>
                    <div class="masa-item <?= $masa['dolu'] ? 'dolu' : '' ?>" 
                         id="hedef-<?= $masa['masa_id'] ?>"
                         onclick="selectHedefMasa(<?= $masa['masa_id'] ?>, '<?= htmlspecialchars($masa['masa_ad']) ?>', <?= $masa['dolu'] ?>)">
                        <div class="masa-icon"><?= $masa['dolu'] ? '🍽️' : '🪑' ?></div>
                        <div class="masa-name"><?= htmlspecialchars($masa['masa_ad']) ?></div>
                        <div class="masa-info">
                            <?= htmlspecialchars($masa['tbl_kat_ad']) ?><br>
                            <?= $masa['dolu'] ? 'Dolu' : 'Boş' ?>
                        </div>
                    </div>
                <?php endforeach; ?>
            </div>
            
            <div class="action-buttons">
                <button class="btn btn-secondary" onclick="goToStep(2)">Geri</button>
                <button class="btn btn-primary" onclick="goToStep(4)" id="step3-next" disabled>İleri</button>
            </div>
        </div>
        
        <!-- Step 4: Onay -->
        <div class="card" id="step4-content" style="display:none;">
            <div class="card-title">✅ İşlem Onayı</div>
            
            <div class="summary">
                <h4 style="margin-bottom:15px;">Aktarım Özeti:</h4>
                <div class="summary-item">
                    <span>Kaynak Masa:</span>
                    <span id="summary-kaynak">-</span>
                </div>
                <div class="summary-item">
                    <span>Hedef Masa:</span>
                    <span id="summary-hedef">-</span>
                </div>
                <div class="summary-item">
                    <span>Aktarım Türü:</span>
                    <span id="summary-tur">-</span>
                </div>
                <div class="summary-item">
                    <span>Aktarılacak Tutar:</span>
                    <span id="summary-tutar">₺0.00</span>
                </div>
            </div>
            
            <div class="alert alert-warning" id="merge-warning" style="display:none; margin-top:15px;">
                ⚠️ Hedef masa dolu. Hesaplar birleştirilecektir.
            </div>
            
            <div class="action-buttons">
                <button class="btn btn-secondary" onclick="goToStep(3)">Geri</button>
                <button class="btn btn-success" onclick="confirmTransfer()">
                    <span id="confirm-text">Aktarımı Onayla</span>
                </button>
            </div>
            
            <div id="loading" class="loading" style="display:none;">
                <div class="spinner"></div>
                <div>İşlem yapılıyor...</div>
            </div>
        </div>
        
        <!-- Sonuç -->
        <div class="card" id="result-content" style="display:none;">
            <div class="alert" id="result-message"></div>
            <div class="action-buttons">
                <a href="index.php" class="btn btn-primary">Ana Sayfa</a>
                <button class="btn btn-secondary" onclick="location.reload()">Yeni Aktarım</button>
            </div>
        </div>
    </div>
    
    <script>
        // Global değişkenler
        let kaynakMasa = null;
        let hedefMasa = null;
        let transferTur = null;
        let seciliUrunler = [];
        let toplamTutar = 0;
        
        // Kaynak masa seçimi
        function selectKaynakMasa(id, ad, adisyon, tutar) {
            kaynakMasa = {
                id: id,
                ad: ad,
                adisyon: adisyon,
                tutar: tutar
            };
            
            // Tüm masaların seçimini kaldır
            document.querySelectorAll('.masa-item').forEach(item => {
                item.classList.remove('selected');
            });
            
            // Seçili masayı işaretle
            event.currentTarget.classList.add('selected');
            
            // Sonraki adıma geç
            setTimeout(() => goToStep(2), 300);
        }
        
        // Aktarım türü seçimi
        function selectTransferType(tur) {
            transferTur = tur;
            
            // Seçimi işaretle
            document.querySelectorAll('.type-option').forEach(item => {
                item.classList.remove('selected');
            });
            event.currentTarget.classList.add('selected');
            
            if (tur === 'secili') {
                // Ürünleri yükle
                loadProducts();
                document.getElementById('product-selection').style.display = 'block';
            } else {
                document.getElementById('product-selection').style.display = 'none';
                document.getElementById('step2-next').disabled = false;
                toplamTutar = kaynakMasa.tutar;
            }
        }
        
        // Ürünleri yükle
        function loadProducts() {
            const formData = new FormData();
            formData.append('ajax', 'get_products');
            formData.append('adisyon_no', kaynakMasa.adisyon);
            
            fetch('', {
                method: 'POST',
                body: formData
            })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    displayProducts(data.products);
                }
            });
        }
        
        // Ürünleri göster
        function displayProducts(products) {
            const container = document.getElementById('product-list');
            container.innerHTML = '';
            
            if (!products || products.length === 0) {
                container.innerHTML = '<div class="alert alert-warning">Ürün bulunamadı!</div>';
                return;
            }
            
            products.forEach(product => {
                const miktar = parseFloat(product.sip_temp_miktar);
                const birimFiyat = parseFloat(product.sip_temp_tutar) / miktar;
                
                const item = document.createElement('div');
                item.className = 'product-item';
                item.style.flexDirection = 'column';
                item.style.alignItems = 'stretch';
                
                item.innerHTML = `
                    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:10px;">
                        <label style="display:flex; align-items:center; flex:1; cursor:pointer;">
                            <input type="checkbox" 
                                   id="check-${product.sip_temp_id}"
                                   value="${product.sip_temp_id}" 
                                   data-max="${miktar}"
                                   data-birim="${birimFiyat}"
                                   data-price="${product.sip_temp_tutar}"
                                   onchange="toggleProduct('${product.sip_temp_id}')">
                            <div class="product-info">
                                <div class="product-name">${product.stk_krt_ad}</div>
                                <div class="product-qty">Mevcut: ${miktar} adet</div>
                            </div>
                        </label>
                        <div class="product-price">₺${parseFloat(product.sip_temp_tutar).toFixed(2)}</div>
                    </div>
                    <div id="qty-control-${product.sip_temp_id}" style="display:none; padding:10px; background:#f0f0f0; border-radius:5px;">
                        <div style="display:flex; align-items:center; justify-content:space-between;">
                            <span style="font-size:14px; color:#666;">Aktarılacak miktar:</span>
                            <div style="display:flex; align-items:center; gap:10px;">
                                <button type="button" class="btn-qty" onclick="changeQty('${product.sip_temp_id}', -1)" style="width:30px; height:30px; border:none; background:#dc3545; color:white; border-radius:5px; cursor:pointer;">-</button>
                                <input type="number" 
                                       id="qty-${product.sip_temp_id}" 
                                       value="${miktar}" 
                                       min="1" 
                                       max="${miktar}"
                                       data-birim="${birimFiyat}"
                                       onchange="updateQty('${product.sip_temp_id}')"
                                       style="width:60px; text-align:center; padding:5px; border:1px solid #ddd; border-radius:5px;">
                                <button type="button" class="btn-qty" onclick="changeQty('${product.sip_temp_id}', 1)" style="width:30px; height:30px; border:none; background:#28a745; color:white; border-radius:5px; cursor:pointer;">+</button>
                            </div>
                        </div>
                        <div style="margin-top:5px; text-align:right; font-size:14px; color:#28a745;">
                            Tutar: <span id="subtotal-${product.sip_temp_id}" style="font-weight:bold;">₺${parseFloat(product.sip_temp_tutar).toFixed(2)}</span>
                        </div>
                    </div>
                `;
                container.appendChild(item);
            });
        }
        
        // Ürün seçimini toggle et
        function toggleProduct(id) {
            const checkbox = document.getElementById('check-' + id);
            const control = document.getElementById('qty-control-' + id);
            
            if (checkbox.checked) {
                control.style.display = 'block';
            } else {
                control.style.display = 'none';
            }
            
            updateSelection();
        }
        
        // Miktar değiştir
        function changeQty(id, change) {
            const input = document.getElementById('qty-' + id);
            const newVal = parseInt(input.value) + change;
            const max = parseInt(input.max);
            
            if (newVal >= 1 && newVal <= max) {
                input.value = newVal;
                updateQty(id);
            }
        }
        
        // Miktar güncelle
        function updateQty(id) {
            const input = document.getElementById('qty-' + id);
            const value = parseInt(input.value);
            const max = parseInt(input.max);
            const birim = parseFloat(input.dataset.birim);
            
            // Min-max kontrolü
            if (value < 1) input.value = 1;
            if (value > max) input.value = max;
            
            // Alt toplam güncelle
            const subtotal = birim * parseInt(input.value);
            document.getElementById('subtotal-' + id).textContent = '₺' + subtotal.toFixed(2);
            
            updateSelection();
        }
        
        // Seçim güncelleme
        function updateSelection() {
            const checkboxes = document.querySelectorAll('#product-list input[type="checkbox"]:checked');
            seciliUrunler = [];
            toplamTutar = 0;
            
            checkboxes.forEach(cb => {
                const id = cb.value;
                const qtyInput = document.getElementById('qty-' + id);
                const qty = parseInt(qtyInput.value);
                const birim = parseFloat(qtyInput.dataset.birim);
                const tutar = qty * birim;
                
                seciliUrunler.push({
                    id: id,
                    miktar: qty,
                    tutar: tutar
                });
                
                toplamTutar += tutar;
            });
            
            document.getElementById('selected-count').textContent = seciliUrunler.length;
            document.getElementById('selected-total').textContent = '₺' + toplamTutar.toFixed(2);
            
            if (seciliUrunler.length > 0) {
                document.getElementById('selection-summary').style.display = 'block';
                document.getElementById('step2-next').disabled = false;
            } else {
                document.getElementById('selection-summary').style.display = 'none';
                document.getElementById('step2-next').disabled = true;
            }
        }
        
        // Hedef masa seçimi
        function selectHedefMasa(id, ad, dolu) {
            // Kaynak masa ile aynı olamaz
            if (id === kaynakMasa.id) {
                alert('Kaynak ve hedef masa aynı olamaz!');
                return;
            }
            
            // Eski seçimi kaldır (kaynak masa hariç)
            document.querySelectorAll('#step3-content .masa-item').forEach(item => {
                item.classList.remove('selected');
            });
            
            hedefMasa = {
                id: id,
                ad: ad,
                dolu: dolu
            };
            
            document.getElementById('hedef-' + id).classList.add('selected');
            document.getElementById('step3-next').disabled = false;
        }
        
        // Adım değiştirme
        function goToStep(step) {
            // Tüm içerikleri gizle
            document.querySelectorAll('[id^="step"][id$="-content"]').forEach(content => {
                content.style.display = 'none';
            });
            
            // Tüm adımları pasif yap
            document.querySelectorAll('.step').forEach(s => {
                s.classList.remove('active', 'completed');
            });
            
            // Seçili adımı göster
            document.getElementById('step' + step + '-content').style.display = 'block';
            
            // Adım göstergesini güncelle
            for (let i = 1; i <= step; i++) {
                const stepEl = document.getElementById('step' + i);
                if (i < step) {
                    stepEl.classList.add('completed');
                } else {
                    stepEl.classList.add('active');
                }
            }
            
            // Onay sayfası için özet hazırla
            if (step === 4) {
                prepareConfirmation();
            }
        }
        
        // Onay sayfası hazırlama
        function prepareConfirmation() {
            document.getElementById('summary-kaynak').textContent = kaynakMasa.ad;
            document.getElementById('summary-hedef').textContent = hedefMasa.ad;
            document.getElementById('summary-tur').textContent = 
                transferTur === 'tum' ? 'Tüm Hesap' : 'Seçili Ürünler (' + seciliUrunler.length + ')';
            document.getElementById('summary-tutar').textContent = '₺' + toplamTutar.toFixed(2);
            
            if (hedefMasa.dolu) {
                document.getElementById('merge-warning').style.display = 'block';
            } else {
                document.getElementById('merge-warning').style.display = 'none';
            }
        }
        
        // Aktarımı onayla
        function confirmTransfer() {
            if (!confirm('Aktarım işlemini onaylıyor musunuz?')) {
                return;
            }
            
            document.getElementById('loading').style.display = 'block';
            document.getElementById('confirm-text').style.display = 'none';
            
            const formData = new FormData();
            formData.append('ajax', 'transfer');
            formData.append('kaynak_adisyon', kaynakMasa.adisyon);
            formData.append('hedef_masa', hedefMasa.id);
            formData.append('tur', transferTur);
            
            if (transferTur === 'secili') {
                // Seçili ürünleri JSON olarak gönder
                formData.append('secili_urunler', JSON.stringify(seciliUrunler));
            }
            
            fetch('', {
                method: 'POST',
                body: formData
            })
            .then(response => response.json())
            .then(data => {
                document.getElementById('loading').style.display = 'none';
                
                // Sonuç sayfasını göster
                document.getElementById('step4-content').style.display = 'none';
                document.getElementById('result-content').style.display = 'block';
                
                const resultMsg = document.getElementById('result-message');
                if (data.success) {
                    resultMsg.className = 'alert alert-success';
                    resultMsg.innerHTML = '✅ ' + data.message;
                } else {
                    resultMsg.className = 'alert alert-error';
                    resultMsg.innerHTML = '❌ Hata: ' + data.message;
                    document.getElementById('confirm-text').style.display = 'inline';
                }
            })
            .catch(error => {
                document.getElementById('loading').style.display = 'none';
                document.getElementById('confirm-text').style.display = 'inline';
                alert('Bir hata oluştu: ' + error);
            });
        }
    </script>
</body>
</html>