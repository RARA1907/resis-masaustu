<?php
// RESIS Auth Controller
// api/controllers/AuthController.php

class AuthController 
{
    private $db;
    
    public function __construct() 
    {
        $this->db = Database::getInstance()->getConnection();
    }
    
    public function login($input) 
    {
        // Giriş verilerini kontrol et
        if ( empty($input['password'])) {
            ApiResponse::error('Kullanıcı  şifre gerekli');
        }
        
       
        $password = $input['password'];
        
        try {
            // Kullanıcıyı veritabanından bul (mevcut tablo yapınıza göre)
            $stmt = $this->db->prepare("
                SELECT 
                    kullanici_id,
                   kullanici_personel_id,
				   kullanici_kod,
                    kullanici_ad,
                    
                    Kullanici_Dept as kullanici_dept
                FROM kullanici 
                WHERE kullanici_kod = ? AND kullanici_durum = '1'
            ");
            
            $stmt->execute([$password]);
            $user = $stmt->fetch();
            
            if (!$user) {
                Logger::info("Login attempt failed for username: $password");
                ApiResponse::error('Kullanıcı  şifre hatalı');
            }
            
            // Şifre kontrolü (mevcut sisteminizde MD5 kullanıyorsanız)
            $passwordValid = false;

                $passwordValid = Security::verifyPassword($password, $user['kullanici_kod']);
            
            
            if (!$passwordValid) {
                Logger::info("Password verification failed for username: $password");
                ApiResponse::error('Kullanıcı adı veya şifre hatalı');
            }
            
            // Son giriş zamanını güncelle
            $this->updateLastLogin($user['kullanici_id']);
            
            // Session oluştur
            SessionManager::set('user_id', $user['kullanici_id']);
            SessionManager::set('username', $user['kullanici_ad']);
            SessionManager::set('user_name', $user['kullanici_ad']);
            SessionManager::set('user_role', $user['kullanici_dept']);
            SessionManager::set('login_time', time());
            
            // JWT token oluştur (opsiyonel, gelecekteki mobil app için)
            $token = $this->generateJWT($user);
            
            Logger::info("User logged in: " . $user['kullanici_ad']);
            
            ApiResponse::success([
                'token' => $token,
                'user' => [
                    'id' => $user['kullanici_id'],
                    'username' => $user['kullanici_ad'],
                    'name' => $user['kullanici_ad'],
                    'role' => $user['kullanici_dept']
                ]
            ], 'Giriş başarılı');
            
        } catch (Exception $e) {
            Logger::error("Login error: " . $e->getMessage());
            ApiResponse::error('Giriş sırasında hata oluştu');
        }
    }
    
    public function logout() 
    {
        $userId = SessionManager::get('user_id');
        
        if ($userId) {
            Logger::info("User logged out: " . SessionManager::get('username'));
        }
        
        SessionManager::destroy();
        
        ApiResponse::success(null, 'Çıkış başarılı');
    }
    
    private function updateLastLogin($userId) 
    {
        try {
            $stmt = $this->db->prepare("
                UPDATE kullanici 
                SET son_giris_tarihi = NOW() 
                WHERE kullanici_id = ?
            ");
            $stmt->execute([$userId]);
        } catch (Exception $e) {
            Logger::error("Failed to update last login: " . $e->getMessage());
        }
    }
    
    private function generateJWT($user) 
    {
        // Basit JWT implementasyonu (production'da gerçek JWT library kullanın)
        $header = json_encode(['typ' => 'JWT', 'alg' => 'HS256']);
        $payload = json_encode([
            'user_id' => $user['kullanici_id'],
            'username' => $user['kullanici_adi'],
            'exp' => time() + JWT_EXPIRE
        ]);
        
        $base64Header = str_replace(['+', '/', '='], ['-', '_', ''], base64_encode($header));
        $base64Payload = str_replace(['+', '/', '='], ['-', '_', ''], base64_encode($payload));
        
        $signature = hash_hmac('sha256', $base64Header . "." . $base64Payload, JWT_SECRET, true);
        $base64Signature = str_replace(['+', '/', '='], ['-', '_', ''], base64_encode($signature));
        
        return $base64Header . "." . $base64Payload . "." . $base64Signature;
    }
    
    // Middleware - API isteklerinde kullanın
    public static function requireAuth() 
    {
        if (!SessionManager::isLoggedIn()) {
            ApiResponse::error('Yetkilendirme gerekli', 401);
        }
        
        // Session timeout kontrolü
        $loginTime = SessionManager::get('login_time');
        if ($loginTime && (time() - $loginTime) > SESSION_TIMEOUT) {
            SessionManager::destroy();
            ApiResponse::error('Oturum süresi dolmuş', 401);
        }
    }
}