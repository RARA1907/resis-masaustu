<?php
if (session_status() == PHP_SESSION_NONE) {
    session_start();
}

// Modern session kontrolü
if (!isset($_SESSION['user_id']) || $_SESSION['user_id'] <= 0) {
    // API çaðrýsý deðilse yönlendir
    if (!isset($_SERVER['REQUEST_URI']) || strpos($_SERVER['REQUEST_URI'], '/api/') === false) {
        // Ana sayfada zaten login formu var, yönlendirme yapmaya gerek yok
        // header('Location: index.php');
        // exit();
    }
}

// index_head.php dosyasý varsa dahil et
if (file_exists('index_head.php')) {
    include 'index_head.php';
}
?>