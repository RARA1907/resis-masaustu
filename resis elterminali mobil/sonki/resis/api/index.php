<?php
// RESIS API Router
// api/index.php

require_once '../config/config.php';

// CORS başlıkları
header('Access-Control-Allow-Origin: *');
header('Access-Control-Allow-Methods: GET, POST, PUT, DELETE, OPTIONS');
header('Access-Control-Allow-Headers: Content-Type, Authorization');

if ($_SERVER['REQUEST_METHOD'] == 'OPTIONS') {
    http_response_code(200);
    exit();
}

// URL'yi parse et
$requestUri = $_SERVER['REQUEST_URI'];
$scriptName = $_SERVER['SCRIPT_NAME'];
$requestUri = str_replace(dirname($scriptName), '', $requestUri);
$requestUri = trim($requestUri, '/');

// Query string'i temizle
$requestUri = explode('?', $requestUri)[0];

$method = $_SERVER['REQUEST_METHOD'];
$segments = explode('/', $requestUri);

// JSON input'u al
$input = json_decode(file_get_contents('php://input'), true) ?? [];

// GET parametrelerini ekle
$input = array_merge($input, $_GET);

// Güvenlik kontrolü
$input = Security::sanitizeInput($input);

try {
    // Router
    switch ($segments[0]) {
        case 'auth':
            require_once 'controllers/AuthController.php';
            $controller = new AuthController();
            
            switch ($segments[1] ?? '') {
                case 'login':
                    if ($method === 'POST') {
                        $controller->login($input);
                    }
                    break;
                case 'logout':
                    if ($method === 'POST') {
                        $controller->logout();
                    }
                    break;
                default:
                    ApiResponse::error('Auth endpoint not found', 404);
            }
            break;
            
        case 'salons':
            require_once 'controllers/SalonController.php';
            $controller = new SalonController();
            
            if ($method === 'GET') {
                $controller->getSalons();
            } else {
                ApiResponse::error('Method not allowed', 405);
            }
            break;
            
        case 'tables':
            require_once 'controllers/TableController.php';
            $controller = new TableController();
            
            if ($method === 'GET' && isset($segments[1])) {
                $controller->getTablesBySalon($segments[1]);
            } else {
                ApiResponse::error('Invalid table endpoint', 400);
            }
            break;
            
        case 'categories':
            require_once 'controllers/MenuController.php';
            $controller = new MenuController();
            
            if ($method === 'GET') {
                $controller->getCategories();
            } else {
                ApiResponse::error('Method not allowed', 405);
            }
            break;
            
        case 'products':
            require_once 'controllers/MenuController.php';
            $controller = new MenuController();
            
            if ($method === 'GET' && isset($segments[1])) {
                $controller->getProductsByCategory($segments[1]);
            } else {
                ApiResponse::error('Invalid products endpoint', 400);
            }
            break;
            
        case 'orders':
            require_once 'controllers/OrderController.php';
            $controller = new OrderController();
            
            switch ($method) {
                case 'GET':
                    if (isset($segments[1])) {
                        $controller->getOrder($segments[1]);
                    } else {
                        $controller->getOrders($input);
                    }
                    break;
                case 'POST':
                    $controller->createOrder($input);
                    break;
                case 'PUT':
                    if (isset($segments[1])) {
                        $controller->updateOrder($segments[1], $input);
                    }
                    break;
                case 'DELETE':
                    if (isset($segments[1])) {
                        $controller->deleteOrder($segments[1]);
                    }
                    break;
                default:
                    ApiResponse::error('Method not allowed', 405);
            }
            break;
            
        case 'payments':
            require_once 'controllers/PaymentController.php';
            $controller = new PaymentController();
            
            if ($method === 'POST') {
                $controller->processPayment($input);
            } else {
                ApiResponse::error('Method not allowed', 405);
            }
            break;
            
        default:
            ApiResponse::error('Endpoint not found', 404);
    }
    
} catch (Exception $e) {
    Logger::error('API Error: ' . $e->getMessage());
    ApiResponse::error('Sunucu hatası oluştu', 500);
}