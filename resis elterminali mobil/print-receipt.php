<?php
require_once __DIR__ . '/config/session.php';
require_once __DIR__ . '/config/database.php';
require_once 'vendor/autoload.php';
checkAuth();

use Mike42\Escpos\Printer;
use Mike42\Escpos\PrintConnectors\NetworkPrintConnector;

$bill_no = $_GET['bill_no'] ?? 0;
$table_id = $_GET['table_id'] ?? 0;

if ($bill_no == 0) {
    die(json_encode(['success' => false, 'message' => 'Adisyon numarası geçersiz']));
}

try {
    // Masa ve adisyon bilgilerini al
    $stmt = $conn->prepare("
        SELECT sd.*, m.masa_ad, m.masa_kat_id
        FROM sip_detay_tbl sd
        JOIN masa_tbl m ON sd.sip_detay_masa_id = m.masa_id
        WHERE sd.sip_detay_adisyon_no = ?
    ");
    $stmt->execute([$bill_no]);
    $adisyon = $stmt->fetch();
    
    if (!$adisyon) {
        die(json_encode(['success' => false, 'message' => 'Adisyon bulunamadı']));
    }
    
    // Yazıcı bilgisini al (kat bazında yazıcı tanımlanmış olabilir)
    $stmt = $conn->prepare("
        SELECT yazici_ip, yazici_port 
        FROM yazici_tanim 
        WHERE yazici_kat_id = ? AND yazici_durum = 1
        LIMIT 1
    ");
    $stmt->execute([$adisyon['masa_kat_id']]);
    $yazici = $stmt->fetch();
    
    if (!$yazici) {
        // Varsayılan yazıcıyı al
        $stmt = $conn->query("
            SELECT yazici_ip, yazici_port 
            FROM yazici_tanim 
            WHERE yazici_varsayilan = 1 AND yazici_durum = 1
            LIMIT 1
        ");
        $yazici = $stmt->fetch();
    }
    
    if (!$yazici) {
        die(json_encode(['success' => false, 'message' => 'Yazıcı tanımlanmamış']));
    }
    
    // Yazıcıya bağlan
    $connector = new NetworkPrintConnector($yazici['yazici_ip'], $yazici['yazici_port'] ?: 9100);
    $printer = new Printer($connector);
    
    // Başlık
    $printer->setJustification(Printer::JUSTIFY_CENTER);
    $printer->selectPrintMode(Printer::MODE_DOUBLE_WIDTH);
    $printer->text("RESIS RESTAURANT\n");
    $printer->selectPrintMode();
    $printer->text("================================\n");
    
    // Adisyon bilgileri
    $printer->setJustification(Printer::JUSTIFY_LEFT);
    $printer->text("Tarih: " . date('d.m.Y H:i', strtotime($adisyon['sip_detay_acilis_tarih'])) . "\n");
    $printer->text("Masa: " . $adisyon['masa_ad'] . "\n");
    $printer->text("Garson: " . $_SESSION['user_name'] . "\n");
    $printer->text("Kuver: " . $adisyon['sip_detay_kuver_adet'] . "\n");
    $printer->text("================================\n");
    
    // Ürünleri listele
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
        // Ürün adı ve miktar
        $urun_adi = mb_substr($item['stk_krt_ad'], 0, 24);
        $miktar = number_format($item['sip_temp_miktar'], 0);
        $birim_fiyat = $item['sip_temp_tutar'] / $item['sip_temp_miktar'];
        $tutar = $item['sip_temp_tutar'];
        
        // Ana satır
        $printer->text(sprintf("%-24s %3s\n", $urun_adi, $miktar));
        $printer->text(sprintf("  %8.2f x %-3s = %10.2f TL\n", 
            $birim_fiyat, 
            $miktar,
            $tutar
        ));
        
        // Ekstra özellikler varsa
        $stmt2 = $conn->prepare("
            SELECT et.ekstra_ad
            FROM ekstra_ekle_tbl ee
            JOIN ekstra_tablo et ON ee.ekstra_ekle_ozellik_id = et.ekstra_id
            WHERE ee.ekstra_ekle_sip_temp_id = ?
        ");
        $stmt2->execute([$item['sip_temp_id']]);
        while($ozellik = $stmt2->fetch()) {
            $printer->text("  * " . $ozellik['ekstra_ad'] . "\n");
        }
        
        // Ekstra malzemeler varsa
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
                $ekstra_text .= " (+" . number_format($malzeme['ekstra_mlzm_ekle_ek_fiyat'], 2) . " TL)";
            }
            $printer->text($ekstra_text . "\n");
        }
        
        if (!empty($item['sip_temp_alt_ad'])) {
            $printer->text("  Not: " . $item['sip_temp_alt_ad'] . "\n");
        }
        
        $printer->text("--------------------------------\n");
        $toplam += $tutar;
    }
    
    // Toplam
    $printer->text("\n");
    $printer->setEmphasis(true);
    $printer->text(sprintf("TOPLAM: %24.2f TL\n", $toplam));
    $printer->setEmphasis(false);
    
    // Alt bilgi
    $printer->text("\n");
    $printer->setJustification(Printer::JUSTIFY_CENTER);
    $printer->text("Afiyet Olsun\n");
    $printer->text("================================\n");
    $printer->text("Adisyon No: " . $bill_no . "\n");
    
    // Kağıdı kes
    $printer->feed(3);
    $printer->cut();
    $printer->close();
    
    echo json_encode(['success' => true, 'message' => 'Adisyon yazdırıldı']);
    
} catch (Exception $e) {
    echo json_encode(['success' => false, 'message' => 'Yazdırma hatası: ' . $e->getMessage()]);
}
?>