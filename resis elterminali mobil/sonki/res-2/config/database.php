<?php
try {
    $host = 'localhost,1433';
    $db = 'Resis';
    $user = 'sa';
    $pass = 'Resis_2024';
    
    $dsn = "sqlsrv:Server=$host;Database=$db";
    $conn = new PDO($dsn, $user, $pass);
    $conn->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
    $conn->setAttribute(PDO::ATTR_DEFAULT_FETCH_MODE, PDO::FETCH_ASSOC);
} catch(PDOException $e) {
    die("Bağlantı hatası: " . $e->getMessage());
}
?>