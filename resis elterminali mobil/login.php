<?php
session_start();
require_once __DIR__ . '/config/database.php';

$error = '';

if ($_SERVER['REQUEST_METHOD'] == 'POST') {
    $kullanici_kod = $_POST['kullanici_kod'] ?? '';
    
    $stmt = $conn->prepare("SELECT * FROM kullanici WHERE kullanici_kod = ? AND kullanici_durum = 1");
    $stmt->execute([$kullanici_kod]);
    $user = $stmt->fetch();
    
    if ($user) {
        $_SESSION['user_id'] = $user['kullanici_id'];
        $_SESSION['user_name'] = $user['kullanici_ad'] ?? $user['kullanici_kod'];
        $_SESSION['user_dept'] = $user['Kullanici_Dept'] ?? 0;
        $_SESSION['last_activity'] = time();
        
        header('Location: index.php');
        exit;
    } else {
        $error = 'Hatalı kullanıcı kodu!';
    }
}
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
    
    <!-- PWA Meta Tags -->
    <meta name="mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-capable" content="yes">
    <meta name="apple-mobile-web-app-status-bar-style" content="black-translucent">
    <meta name="theme-color" content="#667eea">
    <link rel="manifest" href="manifest.json">
    
    <!-- iOS için özel -->
    <link rel="apple-touch-icon" href="icons/icon-192.png">
    <meta name="apple-mobile-web-app-title" content="RESIS POS">
    
    <title>Resis POS - Giriş</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            -webkit-tap-highlight-color: transparent;
            -webkit-user-select: none;
            user-select: none;
        }
        
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Arial, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            overscroll-behavior: contain;
            -webkit-font-smoothing: antialiased;
        }
        
        .login-box {
            background: white;
            padding: 40px;
            border-radius: 15px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
            width: 90%;
            max-width: 400px;
        }
        
        h1 {
            color: #4CAF50;
            text-align: center;
            margin-bottom: 10px;
            font-size: 32px;
        }
        
        h2 {
            color: #666;
            text-align: center;
            margin-bottom: 30px;
            font-size: 18px;
        }
        
        .error {
            background: #f44336;
            color: white;
            padding: 10px;
            border-radius: 5px;
            margin-bottom: 20px;
            text-align: center;
        }
        
        .code-display {
            background: #f8f9fa;
            border: 3px solid #4CAF50;
            border-radius: 10px;
            padding: 20px;
            font-size: 36px;
            text-align: center;
            margin-bottom: 20px;
            font-weight: bold;
            color: #333;
            min-height: 70px;
            display: flex;
            align-items: center;
            justify-content: center;
            letter-spacing: 5px;
        }
        
        .code-display.placeholder {
            color: #999;
            font-size: 20px;
            letter-spacing: normal;
        }
        
        .numpad-container {
            margin-bottom: 20px;
        }
        
        .numpad-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 10px;
            margin-bottom: 15px;
        }
        
        .numpad-btn {
            padding: 20px;
            border: 2px solid #dee2e6;
            background: white;
            border-radius: 10px;
            font-size: 24px;
            font-weight: bold;
            cursor: pointer;
            transition: all 0.2s;
            color: #333;
            min-height: 60px;
        }
        
        .numpad-btn:hover {
            background: #f8f9fa;
            transform: scale(0.98);
        }
        
        .numpad-btn:active {
            transform: scale(0.95);
            background: #e9ecef;
        }
        
        .numpad-btn.clear {
            background: #ffc107;
            color: white;
            border-color: #ffc107;
        }
        
        .numpad-btn.delete {
            background: #dc3545;
            color: white;
            border-color: #dc3545;
        }
        
        .numpad-btn.clear:hover {
            background: #e0a800;
            border-color: #e0a800;
        }
        
        .numpad-btn.delete:hover {
            background: #c82333;
            border-color: #c82333;
        }
        
        .submit-btn {
            width: 100%;
            padding: 15px;
            background: #4CAF50;
            color: white;
            border: none;
            border-radius: 10px;
            font-size: 20px;
            font-weight: bold;
            cursor: pointer;
            transition: all 0.3s;
            touch-action: manipulation;
            min-height: 55px;
        }
        
        .submit-btn:hover {
            background: #45a049;
        }
        
        .submit-btn:active {
            transform: scale(0.98);
        }
        
        .submit-btn:disabled {
            background: #ccc;
            cursor: not-allowed;
        }
        
        #installBanner {
            display: none;
            background: #4CAF50;
            color: white;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
            text-align: center;
        }
        
        #installBanner button {
            background: white;
            color: #4CAF50;
            padding: 8px 20px;
            font-size: 14px;
            margin-top: 10px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }
        
        .ios-install {
            display: none;
            background: #007AFF;
            color: white;
            padding: 10px;
            border-radius: 8px;
            margin-top: 20px;
            font-size: 14px;
            text-align: center;
        }
        
        /* Gizli input - form submit için gerekli */
        input[type="hidden"] {
            display: none;
        }
    </style>
</head>
<body>
    <div class="login-box">
        <div id="installBanner">
            <p>📱 Uygulamayı telefonunuza kurun!</p>
            <button onclick="installPWA()">HEMEN KUR</button>
        </div>
        
        <h1>Resis POS</h1>
        <h2>El Terminali Sistemi</h2>
        
        <?php if ($error): ?>
            <div class="error"><?= $error ?></div>
        <?php endif; ?>
        
        <form method="POST" id="loginForm">
            <input type="hidden" name="kullanici_kod" id="kullanici_kod" value="">
            
            <div class="code-display" id="codeDisplay">
                <span class="placeholder">Kullanıcı Kodu Girin</span>
            </div>
            
            <div class="numpad-container">
                <div class="numpad-grid">
                    <button type="button" class="numpad-btn" onclick="appendNumber(1)">1</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(2)">2</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(3)">3</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(4)">4</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(5)">5</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(6)">6</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(7)">7</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(8)">8</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(9)">9</button>
                    <button type="button" class="numpad-btn clear" onclick="clearCode()">C</button>
                    <button type="button" class="numpad-btn" onclick="appendNumber(0)">0</button>
                    <button type="button" class="numpad-btn delete" onclick="deleteLastDigit()">←</button>
                </div>
            </div>
            
            <button type="submit" class="submit-btn" id="submitBtn" disabled>GİRİŞ YAP</button>
        </form>
        
        <div class="ios-install" id="iosInstall">
            📱 iOS: Safari'de <strong>Paylaş</strong> butonuna basın ve <strong>"Ana Ekrana Ekle"</strong> seçin
        </div>
    </div>
    
    <script>
        let currentCode = "";
        
        function updateDisplay() {
            const display = document.getElementById('codeDisplay');
            const submitBtn = document.getElementById('submitBtn');
            const hiddenInput = document.getElementById('kullanici_kod');
            
            if (currentCode.length > 0) {
                // Güvenlik için rakamları * ile göster
                display.innerHTML = currentCode.split('').map(() => '•').join('');
                display.classList.remove('placeholder');
                submitBtn.disabled = false;
                hiddenInput.value = currentCode;
            } else {
                display.innerHTML = '<span class="placeholder">Kullanıcı Kodu Girin</span>';
                display.classList.add('placeholder');
                submitBtn.disabled = true;
                hiddenInput.value = '';
            }
        }
        
        function appendNumber(num) {
            // Maksimum 10 haneli kod girişi
            if (currentCode.length < 10) {
                currentCode += num.toString();
                updateDisplay();
            }
        }
        
        function clearCode() {
            currentCode = "";
            updateDisplay();
        }
        
        function deleteLastDigit() {
            if (currentCode.length > 0) {
                currentCode = currentCode.slice(0, -1);
                updateDisplay();
            }
        }
        
        // Enter tuşu ile giriş
        document.addEventListener('keydown', function(e) {
            if (e.key >= '0' && e.key <= '9') {
                appendNumber(e.key);
            } else if (e.key === 'Backspace') {
                deleteLastDigit();
            } else if (e.key === 'Delete' || e.key === 'Escape') {
                clearCode();
            } else if (e.key === 'Enter' && currentCode.length > 0) {
                document.getElementById('loginForm').submit();
            }
        });
        
        // PWA Kurulum
        if ('serviceWorker' in navigator) {
            window.addEventListener('load', () => {
                navigator.serviceWorker.register('sw.js')
                    .then(reg => {
                        console.log('Service Worker kayıt edildi');
                        
                        let deferredPrompt;
                        window.addEventListener('beforeinstallprompt', (e) => {
                            e.preventDefault();
                            deferredPrompt = e;
                            
                            const installBtn = document.createElement('div');
                            installBtn.innerHTML = `
                                <div style="position: fixed; bottom: 20px; left: 20px; right: 20px; 
                                            background: #4CAF50; color: white; padding: 15px; 
                                            border-radius: 10px; text-align: center; z-index: 1000;
                                            box-shadow: 0 4px 6px rgba(0,0,0,0.1);">
                                    📱 Uygulamayı telefonunuza kurun!
                                    <button onclick="installApp()" 
                                            style="display: block; width: 100%; margin-top: 10px; 
                                                   padding: 10px; background: white; color: #4CAF50; 
                                                   border: none; border-radius: 5px; font-weight: bold;">
                                        KURA
                                    </button>
                                </div>
                            `;
                            document.body.appendChild(installBtn);
                            
                            window.installApp = () => {
                                deferredPrompt.prompt();
                                deferredPrompt.userChoice.then((result) => {
                                    if (result.outcome === 'accepted') {
                                        console.log('Uygulama kuruldu');
                                    }
                                    installBtn.remove();
                                });
                            };
                        });
                    })
                    .catch(err => console.error('Service Worker hatası:', err));
            });
        }
        
        // iOS kontrolü
        if (window.navigator.standalone === false) {
            const isIOS = /iPhone|iPad|iPod/.test(navigator.userAgent);
            if (isIOS) {
                const iosPrompt = document.createElement('div');
                iosPrompt.innerHTML = `
                    <div style="position: fixed; bottom: 20px; left: 20px; right: 20px; 
                                background: #007AFF; color: white; padding: 15px; 
                                border-radius: 10px; text-align: center; z-index: 1000;">
                        iOS: Safari'de aşağıdaki Paylaş butonuna basın ve "Ana Ekrana Ekle" seçin ↓
                    </div>
                `;
                setTimeout(() => {
                    document.body.appendChild(iosPrompt);
                    setTimeout(() => iosPrompt.remove(), 10000);
                }, 2000);
            }
        }
    </script>
</body>
</html>