<?php
$conn = null;
try {
    $host = 'localhost,1433';
    $db = 'kkkk';
    $user = 'sa';
    $pass = 'Resis_2025*.';

    $dsn = "sqlsrv:Server=$host;Database=$db";
    $conn = new PDO($dsn, $user, $pass);
    $conn->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
    $conn->setAttribute(PDO::ATTR_DEFAULT_FETCH_MODE, PDO::FETCH_ASSOC);
} catch (Throwable $e) {
    die('Bağlantı hatası: ' . $e->getMessage());
}

if (!$conn instanceof PDO) {
    die('Bağlantı hatası: PDO nesnesi oluşturulamadı.');
}
