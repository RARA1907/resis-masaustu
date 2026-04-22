<?php
// get-ip.php - Ana klasöre kaydedin
header('Content-Type: application/json');

function getServerIP() {
    // 1. Önce SERVER_ADDR dene
    if (!empty($_SERVER['SERVER_ADDR']) && $_SERVER['SERVER_ADDR'] !== '127.0.0.1') {
        return $_SERVER['SERVER_ADDR'];
    }
    
    // 2. Windows ipconfig komutu
    if (strtoupper(substr(PHP_OS, 0, 3)) === 'WIN') {
        $output = shell_exec('ipconfig');
        preg_match('/IPv4.*?: (192\.168\.\d+\.\d+|10\.\d+\.\d+\.\d+)/', $output, $matches);
        if (isset($matches[1])) {
            return $matches[1];
        }
    }
    
    // 3. Linux/Mac için
    $output = shell_exec('hostname -I');
    if ($output) {
        $ips = explode(' ', trim($output));
        foreach ($ips as $ip) {
            if (filter_var($ip, FILTER_VALIDATE_IP, FILTER_FLAG_IPV4)) {
                if (strpos($ip, '192.168.') === 0 || strpos($ip, '10.') === 0) {
                    return $ip;
                }
            }
        }
    }
    
    // 4. Varsayılan
    return '192.168.1.100';
}

$ip = getServerIP();
$url = "http://{$ip}/login.php";

echo json_encode([
    'ip' => $ip,
    'url' => $url,
    'qr' => "https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=" . urlencode($url)
]);
?>