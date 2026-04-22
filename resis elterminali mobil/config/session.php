<?php
session_start();

// Session güvenlik
if (!isset($_SESSION['csrf_token'])) {
    $_SESSION['csrf_token'] = bin2hex(random_bytes(32));
}

// Oturum zaman aşımı (5 dakika)
if (isset($_SESSION['last_activity']) && (time() - $_SESSION['last_activity'] > 300)) {
    session_unset();
    session_destroy();
    header("Location: login.php");
    exit;
}
$_SESSION['last_activity'] = time();

// Kullanıcı kontrolü
function checkAuth() {
    if (!isset($_SESSION['user_id'])) {
        header('Location: login.php');
        exit;
    }
}

/** sip_temp_alt_ad kullanıcı notu (genelde VARCHAR/NVARCHAR kısa); taşma hatasını önler */
if (!defined('SIP_TEMP_NOTE_MAX')) {
    define('SIP_TEMP_NOTE_MAX', 50);
}

function limit_sip_temp_note($text) {
    $text = is_string($text) ? trim($text) : '';
    if ($text === '') {
        return '';
    }
    $max = (int) SIP_TEMP_NOTE_MAX;
    if (function_exists('mb_substr')) {
        return mb_substr($text, 0, $max, 'UTF-8');
    }
    return substr($text, 0, $max);
}

/** 10,20 veya 10.20 → float (floatval('10,20') PHP'de 10 verir; bu düzeltir) */
function parse_locale_float($value) {
    $s = str_replace(["\xc2\xa0", ' '], '', (string) $value);
    $s = str_replace(',', '.', $s);
    return floatval($s);
}

/** stk_krt_satis_tur = 1 → gramajlı ürün */
function is_gramaj_satis_tur($tur) {
    if ($tur === null || $tur === '') {
        return false;
    }
    $t = trim((string) $tur);
    return $t === '1' || (int) $t === 1;
}

/** Sepet / liste: miktar gösterimi (gramajda küsüratlı) */
function format_sip_miktar_html($miktar, $isGramaj) {
    $m = (float) $miktar;
    if ($isGramaj) {
        $s = number_format(abs($m), 3, ',', '.');
        $s = rtrim(rtrim($s, '0'), ',');
        if ($s === '') {
            $s = '0';
        }
        $out = $s . ' gram';
        if ($m < 0) {
            return 'İADE: ' . $out;
        }
        return $out;
    }
    if ($m < 0) {
        return 'İADE: ' . number_format(abs($m), 0, ',', '.') . ' adet';
    }
    return number_format($m, 0, ',', '.') . ' adet';
}
?>