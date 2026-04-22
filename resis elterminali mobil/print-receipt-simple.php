<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
checkAuth();

header('Content-Type: application/json');

$bill_no = $_GET['bill_no'] ?? 0;
$table_id = $_GET['table_id'] ?? 0;

if ($bill_no == 0) {
    die(json_encode(['success' => false, 'message' => 'Adisyon numarası geçersiz']));
}

try {
    // Yazıcı bilgisini al
    $stmt = $conn->prepare("SELECT yazici_ip, yazici_port FROM yazici_tanim WHERE yazici_varsayilan = 1 AND yazici_durum = 1");
    $stmt->execute();
    $yazici = $stmt->fetch();
    
    if (!$yazici) {
        die(json_encode(['success' => false, 'message' => 'Yazıcı tanımlanmamış']));
    }
    
    // Adisyon bilgilerini al
    $stmt = $conn->prepare("
        SELECT sd.*, m.masa_ad 
        FROM sip_detay_tbl sd
        JOIN masa_tbl m ON sd.sip_detay_masa_id = m.masa_id
        WHERE sd.sip_detay_adisyon_no = ?
    ");
    $stmt->execute([$bill_no]);
    $adisyon = $stmt->fetch();
    
    if (!$adisyon) {
        die(json_encode(['success' => false, 'message' => 'Adisyon bulunamadı']));
    }
    
    $printer_ip = $yazici['yazici_ip'];
    $printer_port = $yazici['yazici_port'] ?: 9100;
    
    // Socket bağlantısı
    $socket = @fsockopen($printer_ip, $printer_port, $errno, $errstr, 5);
    
    if (!$socket) {
        die(json_encode(['success' => false, 'message' => "Yazıcıya bağlanılamadı: $errstr ($printer_ip:$printer_port)"]));
    }
    
    // ESC/POS komutları
    $ESC = chr(27);
    $GS = chr(29);
    $LF = chr(10);
    
    // Yazıcıyı sıfırla
    fwrite($socket, $ESC . "@");
    
    // Türkçe karakter desteği için Code Page 857 (Turkish)
    fwrite($socket, $ESC . "t" . chr(13));
    
    // Başlık - Ortala ve büyük font
    fwrite($socket, $ESC . "a" . chr(1)); // Ortala
    fwrite($socket, $ESC . "!" . chr(48)); // Büyük ve kalın
    fwrite($socket, "RESIS RESTAURANT" . $LF);
    fwrite($socket, $ESC . "!" . chr(0)); // Normal font
    fwrite($socket, "================================" . $LF);
    
    // Sola yasla
    fwrite($socket, $ESC . "a" . chr(0));
    
    // Adisyon bilgileri
    fwrite($socket, "Tarih : " . date('d.m.Y H:i', strtotime($adisyon['sip_detay_acilis_tarih'])) . $LF);
    fwrite($socket, "Masa  : " . $adisyon['masa_ad'] . $LF);
    fwrite($socket, "Garson: " . $_SESSION['user_name'] . $LF);
    fwrite($socket, "Kuver : " . $adisyon['sip_detay_kuver_adet'] . $LF);
    fwrite($socket, "Adisyon No: " . $bill_no . $LF);
    fwrite($socket, "================================" . $LF);
    
    // Ürünleri al
    $stmt = $conn->prepare("
        SELECT st.*, sk.stk_krt_ad
        FROM sip_temp_tbl st
        JOIN stk_krt_tbl sk ON st.sip_temp_stk_krt_id = sk.stk_krt_id
        WHERE st.sip_temp_adisyon_no = ? AND st.sip_temp_alt_tip = 0
        ORDER BY st.sip_temp_id
    ");
    $stmt->execute([$bill_no]);
    
    $toplam = 0;
    while($item = $stmt->fetch()) {
        $urun_adi = mb_substr($item['stk_krt_ad'], 0, 24);
        $miktar = number_format($item['sip_temp_miktar'], 0);
        $porsiyon = $item['sip_temp_porsiyon_miktar'];
        $tutar = $item['sip_temp_tutar'];
        
        // Ürün satırı
        $satir = sprintf("%-24s %3s", $urun_adi, $miktar);
        fwrite($socket, $satir . $LF);
        
        // Birim fiyat ve toplam
        if ($item['sip_temp_miktar'] > 0) {
            $birim_fiyat = $tutar / ($item['sip_temp_miktar'] * $porsiyon);
            $detay = sprintf("  %8.2f x %s = %10.2f TL", $birim_fiyat, $miktar, $tutar);
            fwrite($socket, $detay . $LF);
        }
        
        // Porsiyon bilgisi
        if ($porsiyon != 1) {
            fwrite($socket, "  Porsiyon: " . $porsiyon . $LF);
        }
        
        // Ekstra özellikler
        $stmt2 = $conn->prepare("
            SELECT tbl_ekstra_urun_ozellik_ad
            FROM ekstra_ekle_tbl ee
            JOIN tbl_ekstra_urun teu ON ee.ekstra_ekle_ozellik_id = teu.tbl_ekstra_urun_ozellik_id
            WHERE ee.ekstra_ekle_sip_temp_id = ?
            GROUP BY tbl_ekstra_urun_ozellik_ad
        ");
        $stmt2->execute([$item['sip_temp_id']]);
        while($ozellik = $stmt2->fetch()) {
            fwrite($socket, "  * " . $ozellik['tbl_ekstra_urun_ozellik_ad'] . $LF);
        }
        
        // Ekstra malzemeler
        $stmt3 = $conn->prepare("
            SELECT em.*, sk.stk_krt_ad
            FROM ekstra_mlzm_ekle_tbl em
            JOIN stk_krt_tbl sk ON em.ekstra_mlzm_ekle_mlzm_id = sk.stk_krt_id
            WHERE em.ekstra_mlzm_ekle_sip_temp_id = ?
        ");
        $stmt3->execute([$item['sip_temp_id']]);
        while($malzeme = $stmt3->fetch()) {
            $ekstra_text = "  + " . $malzeme['stk_krt_ad'];
            if ($malzeme['ekstra_mlzm_ekle_ek_fiyat'] > 0) {
                $ekstra_text .= sprintf(" (+%.2f TL)", $malzeme['ekstra_mlzm_ekle_ek_fiyat']);
            }
            fwrite($socket, $ekstra_text . $LF);
        }
        
        if (!empty($item['sip_temp_alt_ad'])) {
            fwrite($socket, "  Not: " . $item['sip_temp_alt_ad'] . $LF);
        }
        
        fwrite($socket, "--------------------------------" . $LF);
        $toplam += $tutar;
    }
    
    // Toplam - Kalın font
    fwrite($socket, $LF);
    fwrite($socket, $ESC . "!" . chr(16)); // Kalın
    fwrite($socket, sprintf("TOPLAM: %24.2f TL", $toplam) . $LF);
    fwrite($socket, $ESC . "!" . chr(0)); // Normal
    
    // Alt bilgi
    fwrite($socket, $LF);
    fwrite($socket, $ESC . "a" . chr(1)); // Ortala
    fwrite($socket, "Afiyet Olsun" . $LF);
    fwrite($socket, "================================" . $LF);
    
    // Tarih ve saat
    fwrite($socket, date('d.m.Y H:i:s') . $LF);
    
    // Boşluk ve kes
    fwrite($socket, $LF . $LF . $LF);
    
    // Kağıdı kes
    fwrite($socket, $GS . "V" . chr(0));
    
    // Bağlantıyı kapat
    fclose($socket);
    
    // Log kaydet (opsiyonel)
    $stmt = $conn->prepare("
        INSERT INTO print_log (adisyon_no, yazici_ip, yazdiran_user, yazdirilma_tarih) 
        VALUES (?, ?, ?, GETDATE())
    ");
    @$stmt->execute([$bill_no, $printer_ip, $_SESSION['user_id']]);
    
    echo json_encode(['success' => true, 'message' => 'Adisyon yazdırıldı']);
    
} catch(Exception $e) {
    echo json_encode(['success' => false, 'message' => 'Hata: ' . $e->getMessage()]);
}
?>