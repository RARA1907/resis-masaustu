<?php
session_start();
require_once 'config/database.php';

$error = '';

if ($_SERVER['REQUEST_METHOD'] == 'POST') {
    $kullanici_kod = $_POST['kullanici_kod'] ?? '';
    
    $stmt = $conn->prepare("SELECT * FROM kullanici WHERE kullanici_kod = ? AND kullanici_durum = 1 AND kullanici_pda = 1");
    $stmt->execute([$kullanici_kod]);
    $user = $stmt->fetch();
    
    if ($user) {
        $_SESSION['user_id'] = $user['kullanici_id'];
        $_SESSION['user_name'] = $user['kullanici_ad'];
        $_SESSION['user_dept'] = $user['Kullanici_Dept'];
        $_SESSION['last_activity'] = time();
        
        header('Location: index.php');
        exit;
    } else {
        $error = 'Hatalı kullanıcı kodu veya yetkisiz erişim!';
    }
}
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Resis POS - Giriş</title>
    <link rel="stylesheet" href="assets/style.css">
</head>
<body>
    <div class="container">
        <div class="login-box">
            <h1>Resis POS</h1>
            <h2>El Terminali</h2>
            
            <?php if ($error): ?>
                <div class="alert alert-danger"><?= $error ?></div>
            <?php endif; ?>
            
            <form method="POST">
                <div class="form-group">
                    <input type="text" name="kullanici_kod" placeholder="Kullanıcı Kodu" required autofocus>
                </div>
                <button type="submit" class="btn btn-primary btn-block">Giriş Yap</button>
            </form>
        </div>
    </div>
</body>
</html>