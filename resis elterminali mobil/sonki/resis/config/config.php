<?php
// RESIS - IIS MSSQL Konfigürasyon
// config/config.php

// Hata raporlama
error_reporting(E_ALL);
ini_set('display_errors', 1);

// Uygulama ayarları
define('APP_NAME', 'RESIS');
define('APP_VERSION', '2.0');
define('APP_DEBUG', true);

// MSSQL Veritabanı ayarları
define('DB_HOST', '10.10.19.2'); // veya MSSQL server adınız
define('DB_PORT', '1433');
define('DB_NAME', 'resis');
define('DB_USER', 'atahannet');
define('DB_PASS', 'HgzVEMNloWb12of');

// API ayarları
define('API_PREFIX', '/api');
define('JWT_SECRET', 'resis_jwt_secret_key_2024_make_it_very_long');
define('JWT_EXPIRE', 86400);

// Dosya yolları
define('ROOT_PATH', dirname(dirname(__FILE__)));
define('API_PATH', ROOT_PATH . '/api');
define('ASSETS_PATH', ROOT_PATH . '/assets');
define('INCLUDE_PATH', ROOT_PATH . '/include');

// Güvenlik ayarları
define('SESSION_TIMEOUT', 3600);
define('MAX_LOGIN_ATTEMPTS', 5);
define('LOGIN_BLOCK_TIME', 900);

// Zaman dilimi
date_default_timezone_set('Europe/Istanbul');

// Mevcut content.php dosyanızı dahil et
if (file_exists(INCLUDE_PATH . '/content.php')) {
    require_once INCLUDE_PATH . '/content.php';
}

// Modern PDO MSSQL bağlantısı
class Database 
{
    private static $instance = null;
    private $connection;
    
    private function __construct() 
    {
        try {
            // MSSQL için PDO DSN
            $dsn = "sqlsrv:Server=" . DB_HOST . "," . DB_PORT . ";Database=" . DB_NAME;
            
            $this->connection = new PDO($dsn, DB_USER, DB_PASS, [
                PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
                PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
                PDO::SQLSRV_ATTR_ENCODING => PDO::SQLSRV_ENCODING_UTF8,
            ]);
            
        } catch (PDOException $e) {
            // Alternatif olarak eski mssql bağlantısını dene
            $this->tryLegacyConnection();
        }
    }
    
    private function tryLegacyConnection() 
    {
        try {
            // ODBC bağlantısı
            $dsn = "odbc:Driver={SQL Server};Server=" . DB_HOST . ";Port=" . DB_PORT . ";Database=" . DB_NAME . ";";
            
            $this->connection = new PDO($dsn, DB_USER, DB_PASS, [
                PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
                PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
            ]);
            
        } catch (PDOException $e) {
            error_log("Database connection failed: " . $e->getMessage());
            die(json_encode(['success' => false, 'message' => 'Veritabanı bağlantısı başarısız: ' . $e->getMessage()]));
        }
    }
    
    public static function getInstance() 
    {
        if (self::$instance === null) {
            self::$instance = new self();
        }
        return self::$instance;
    }
    
    public function getConnection() 
    {
        return $this->connection;
    }
    
    // MSSQL için özel query metodları
    public function query($sql, $params = []) 
    {
        try {
            $stmt = $this->connection->prepare($sql);
            $stmt->execute($params);
            return $stmt;
        } catch (PDOException $e) {
            Logger::error("Query failed: " . $e->getMessage() . " SQL: " . $sql);
            throw $e;
        }
    }
}

// API Response Helper
class ApiResponse 
{
    public static function success($data = null, $message = null) 
    {
        header('Content-Type: application/json; charset=utf-8');
        echo json_encode([
            'success' => true,
            'data' => $data,
            'message' => $message
        ], JSON_UNESCAPED_UNICODE);
        exit;
    }
    
    public static function error($message, $code = 400) 
    {
        header('Content-Type: application/json; charset=utf-8');
        http_response_code($code);
        echo json_encode([
            'success' => false,
            'message' => $message,
            'code' => $code
        ], JSON_UNESCAPED_UNICODE);
        exit;
    }
}

// Güvenlik fonksiyonları
class Security 
{
    public static function sanitizeInput($input) 
    {
        if (is_array($input)) {
            return array_map([self::class, 'sanitizeInput'], $input);
        }
        return htmlspecialchars(trim($input), ENT_QUOTES, 'UTF-8');
    }
    
    public static function generateToken($length = 32) 
    {
        return bin2hex(random_bytes($length));
    }
    
    public static function hashPassword($password) 
    {
        return password_hash($password, PASSWORD_DEFAULT);
    }
    
    public static function verifyPassword($password, $hash) 
    {
        return password_verify($password, $hash);
    }
}

// Logger sınıfı
class Logger 
{
    public static function log($message, $level = 'INFO') 
    {
        $logFile = ROOT_PATH . '/logs/app.log';
        $logDir = dirname($logFile);
        
        if (!file_exists($logDir)) {
            mkdir($logDir, 0755, true);
        }
        
        $timestamp = date('Y-m-d H:i:s');
        $logMessage = "[$timestamp] [$level] $message" . PHP_EOL;
        
        file_put_contents($logFile, $logMessage, FILE_APPEND | LOCK_EX);
    }
    
    public static function error($message) 
    {
        self::log($message, 'ERROR');
    }
    
    public static function info($message) 
    {
        self::log($message, 'INFO');
    }
}

// Session yönetimi
class SessionManager 
{
    public static function start() 
    {
        if (session_status() == PHP_SESSION_NONE) {
            session_start();
        }
    }
    
    public static function set($key, $value) 
    {
        self::start();
        $_SESSION[$key] = $value;
    }
    
    public static function get($key, $default = null) 
    {
        self::start();
        return $_SESSION[$key] ?? $default;
    }
    
    public static function destroy() 
    {
        self::start();
        session_destroy();
    }
    
    public static function isLoggedIn() 
    {
        return self::get('user_id') !== null;
    }
}

// MSSQL Uyumluluk Helper'ı
class MSSQLHelper 
{
    private static $db;
    
    public static function init() 
    {
        self::$db = Database::getInstance()->getConnection();
    }
    
    // MSSQL'e özel tarih formatları
    public static function formatDate($date = null) 
    {
        if ($date === null) {
            return "GETDATE()";
        }
        return "'" . date('Y-m-d H:i:s', strtotime($date)) . "'";
    }
    
    // TOP clause için LIMIT dönüşümü
    public static function limitQuery($sql, $limit) 
    {
        if (stripos($sql, 'SELECT') === 0) {
            return str_replace('SELECT', "SELECT TOP $limit", $sql);
        }
        return $sql;
    }
    
    // MSSQL string fonksiyonları
    public static function concat(...$fields) 
    {
        return implode(' + ', $fields);
    }
}

// Test bağlantısı
try {
    $db = Database::getInstance();
    if (APP_DEBUG) {
        Logger::info("Database connection successful");
    }
} catch (Exception $e) {
    Logger::error("Database connection failed: " . $e->getMessage());
    if (APP_DEBUG) {
        die("Database connection error: " . $e->getMessage());
    }
}