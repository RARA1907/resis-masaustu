<?php
// api.php - Ana API dosyası
header('Content-Type: application/json');
header('Access-Control-Allow-Origin: *');
header('Access-Control-Allow-Methods: GET, POST, PUT, DELETE');
header('Access-Control-Allow-Headers: Content-Type');

include('include/conn.php');

$method = $_SERVER['REQUEST_METHOD'];
$path = isset($_GET['path']) ? $_GET['path'] : '';
$segments = explode('/', trim($path, '/'));

switch($method) {
    case 'GET':
        handleGet($segments);
        break;
    case 'POST':
        handlePost($segments);
        break;
    case 'PUT':
        handlePut($segments);
        break;
    case 'DELETE':
        handleDelete($segments);
        break;
}

function handleGet($segments) {
    switch($segments[0]) {
        case 'floors':
            getFloors();
            break;
        case 'tables':
            getTables($segments[1] ?? null);
            break;
        case 'products':
            getProducts($segments[1] ?? null);
            break;
        case 'order':
            getOrder($segments[1] ?? null);
            break;
        case 'categories':
            getCategories();
            break;
        case 'product-extras':
            getProductExtras($segments[1] ?? null);
            break;
        default:
            http_response_code(404);
            echo json_encode(['error' => 'Endpoint not found']);
    }
}

function handlePost($segments) {
    $input = json_decode(file_get_contents('php://input'), true);
    
    switch($segments[0]) {
        case 'login':
            login($input);
            break;
        case 'order':
            if($segments[1] == 'create') {
                createOrder($input);
            } elseif($segments[1] == 'add-item') {
                addOrderItem($input);
            }
            break;
        case 'kitchen':
            if($segments[1] == 'send') {
                sendToKitchen($input);
            }
            break;
        case 'payment':
            processPayment($input);
            break;
        case 'table':
            if($segments[1] == 'close') {
                closeTable($input);
            } elseif($segments[1] == 'transfer') {
                transferTable($input);
            }
            break;
        default:
            http_response_code(404);
            echo json_encode(['error' => 'Endpoint not found']);
    }
}

// GET Endpoints
function getFloors() {
    $sql = "SELECT tbl_kat_id, tbl_kat_ad FROM tbl_kat_tanim WHERE kat_durum='1' ORDER BY tbl_kat_ad";
    $result = mssql_query($sql);
    $floors = [];
    
    while($row = mssql_fetch_assoc($result)) {
        $floors[] = [
            'id' => $row['tbl_kat_id'],
            'name' => $row['tbl_kat_ad']
        ];
    }
    
    echo json_encode(['floors' => $floors]);
}

function getTables($floor_id) {
    if(!$floor_id) {
        http_response_code(400);
        echo json_encode(['error' => 'Floor ID required']);
        return;
    }
    
    $sql = "SELECT m.masa_id, m.masa_ad, 
                   CASE WHEN s.sip_detay_masa_durum = '0' THEN 'occupied' ELSE 'empty' END as status,
                   s.sip_detay_adisyon_no
            FROM masa_tbl m 
            LEFT JOIN sip_detay_tbl s ON m.masa_id = s.sip_detay_masa_id AND s.sip_detay_masa_durum = '0'
            WHERE m.masa_kat_id = '$floor_id' AND m.masa_durum = '1'
            ORDER BY m.masa_ad";
    
    $result = mssql_query($sql);
    $tables = [];
    
    while($row = mssql_fetch_assoc($result)) {
        $tables[] = [
            'id' => $row['masa_id'],
            'name' => $row['masa_ad'],
            'status' => $row['status'] ?: 'empty',
            'adisyon_no' => $row['sip_detay_adisyon_no']
        ];
    }
    
    echo json_encode(['tables' => $tables]);
}

function getCategories() {
    $sql = "SELECT Kategori_id, Kategori_Ad FROM kategori WHERE Kategori_Grub='5' ORDER BY Kategori_sira";
    $result = mssql_query($sql);
    $categories = [];
    
    while($row = mssql_fetch_assoc($result)) {
        $categories[] = [
            'id' => $row['Kategori_id'],
            'name' => $row['Kategori_Ad']
        ];
    }
    
    echo json_encode(['categories' => $categories]);
}

function getProducts($category_id) {
    if(!$category_id) {
        http_response_code(400);
        echo json_encode(['error' => 'Category ID required']);
        return;
    }
    
    $sql = "SELECT s.stk_krt_id, s.stk_krt_ad, s.stk_krt_satis_fiyat_1, s.stk_krt_satis_tur
            FROM stk_krt_tbl s, tbl_kategori_urun k 
            WHERE s.stk_krt_id = k.tbl_kategori_urun_urun_id 
            AND k.tbl_kategori_urun_kat_id = '$category_id' 
            AND s.stk_krt_durum = '1'
            ORDER BY k.tbl_kategori_urun_sira_no";
    
    $result = mssql_query($sql);
    $products = [];
    
    while($row = mssql_fetch_assoc($result)) {
        $products[] = [
            'id' => $row['stk_krt_id'],
            'name' => $row['stk_krt_ad'],
            'price' => floatval($row['stk_krt_satis_fiyat_1']),
            'type' => $row['stk_krt_satis_tur'] // 0=normal, 1=weighted
        ];
    }
    
    echo json_encode(['products' => $products]);
}

function getOrder($table_id) {
    if(!$table_id) {
        http_response_code(400);
        echo json_encode(['error' => 'Table ID required']);
        return;
    }
    
    // Get order details
    $sql = "SELECT sip_detay_adisyon_no, sip_detay_tutar, sip_detay_kuver_adet 
            FROM sip_detay_tbl 
            WHERE sip_detay_masa_id = '$table_id' AND sip_detay_masa_durum = '0'";
    
    $result = mssql_query($sql);
    $order_info = mssql_fetch_assoc($result);
    
    if(!$order_info) {
        echo json_encode(['order' => null]);
        return;
    }
    
    // Get order items
    $adisyon_no = $order_info['sip_detay_adisyon_no'];
    $sql = "SELECT st.sip_temp_id, st.sip_temp_stk_krt_id, s.stk_krt_ad,
                   st.sip_temp_miktar, st.sip_temp_tutar, st.sip_temp_durum,
                   st.sip_temp_ozellik, st.sip_temp_ek_kayit_zaman,
                   st.sip_temp_porsiyon_miktar
            FROM sip_temp_tbl st, stk_krt_tbl s
            WHERE st.sip_temp_stk_krt_id = s.stk_krt_id
            AND st.sip_temp_adisyon_no = '$adisyon_no'
            AND st.sip_temp_alt_tip = '0'
            ORDER BY st.sip_temp_ek_kayit_zaman";
    
    $result = mssql_query($sql);
    $items = [];
    
    while($row = mssql_fetch_assoc($result)) {
        $items[] = [
            'id' => $row['sip_temp_id'],
            'product_id' => $row['sip_temp_stk_krt_id'],
            'name' => $row['stk_krt_ad'],
            'quantity' => intval($row['sip_temp_miktar']),
            'portion' => floatval($row['sip_temp_porsiyon_miktar']),
            'price' => floatval($row['sip_temp_tutar']),
            'status' => $row['sip_temp_durum'], // 0=pending, 1=sent, 2=completed
            'notes' => $row['sip_temp_ozellik'],
            'timestamp' => $row['sip_temp_ek_kayit_zaman'],
            'can_delete' => $row['sip_temp_durum'] == '0'
        ];
    }
    
    echo json_encode([
        'order' => [
            'adisyon_no' => $adisyon_no,
            'total' => floatval($order_info['sip_detay_tutar']),
            'kuver' => intval($order_info['sip_detay_kuver_adet']),
            'items' => $items
        ]
    ]);
}

function getProductExtras($product_id) {
    if(!$product_id) {
        http_response_code(400);
        echo json_encode(['error' => 'Product ID required']);
        return;
    }
    
    // Get extra properties
    $sql = "SELECT tbl_ekstra_urun_ozellik_id, tbl_ekstra_urun_ozellik_ad 
            FROM tbl_ekstra_urun 
            WHERE tbl_ekstra_urun_kategori_id IN (
                SELECT tbl_kategori_urun_kat_id 
                FROM tbl_kategori_urun 
                WHERE tbl_kategori_urun_urun_id = '$product_id'
            )";
    
    $result = mssql_query($sql);
    $properties = [];
    
    while($row = mssql_fetch_assoc($result)) {
        $properties[] = [
            'id' => $row['tbl_ekstra_urun_ozellik_id'],
            'name' => $row['tbl_ekstra_urun_ozellik_ad']
        ];
    }
    
    // Get extra ingredients
    $sql = "SELECT e.ekstra_urun_mlzm_mlzm_id, s.stk_krt_ad, e.ekstra_urun_mlzm_ek_fiyat
            FROM ekstra_urun_mlzm_tbl e, stk_krt_tbl s
            WHERE e.ekstra_urun_mlzm_mlzm_id = s.stk_krt_id
            AND e.ekstra_urun_mlzm_stk_krt_id = '$product_id'
            AND e.ekstra_urun_mlzm_zorunlu = '0'";
    
    $result = mssql_query($sql);
    $ingredients = [];
    
    while($row = mssql_fetch_assoc($result)) {
        $ingredients[] = [
            'id' => $row['ekstra_urun_mlzm_mlzm_id'],
            'name' => $row['stk_krt_ad'],
            'price' => floatval($row['ekstra_urun_mlzm_ek_fiyat'])
        ];
    }
    
    echo json_encode([
        'properties' => $properties,
        'ingredients' => $ingredients
    ]);
}

// POST Endpoints
function login($input) {
    $user_code = $input['kullanici_kod'] ?? '';
    
    if(!$user_code) {
        http_response_code(400);
        echo json_encode(['error' => 'User code required']);
        return;
    }
    
    $sql = "SELECT kullanici_id, kullanici_kod, Kullanici_Dept 
            FROM kullanici 
            WHERE kullanici_kod = '$user_code' 
            AND kullanici_durum = '1' 
            AND kullanici_pda = '1'";
    
    $result = mssql_query($sql);
    $user = mssql_fetch_assoc($result);
    
    if(!$user) {
        http_response_code(401);
        echo json_encode(['error' => 'Invalid user or not authorized for PDA']);
        return;
    }
    
    echo json_encode([
        'user' => [
            'id' => $user['kullanici_id'],
            'code' => $user['kullanici_kod'],
            'department' => $user['Kullanici_Dept']
        ]
    ]);
}

function createOrder($input) {
    $table_id = $input['table_id'] ?? '';
    $user_id = $input['user_id'] ?? '';
    $kuver = $input['kuver'] ?? 1;
    
    if(!$table_id || !$user_id) {
        http_response_code(400);
        echo json_encode(['error' => 'Table ID and User ID required']);
        return;
    }
    
    // Check if table already has open order
    $sql = "SELECT sip_detay_adisyon_no FROM sip_detay_tbl 
            WHERE sip_detay_masa_id = '$table_id' AND sip_detay_masa_durum = '0'";
    $result = mssql_query($sql);
    
    if(mssql_num_rows($result) > 0) {
        $row = mssql_fetch_assoc($result);
        echo json_encode(['adisyon_no' => $row['sip_detay_adisyon_no']]);
        return;
    }
    
    // Get next adisyon number
    $sql = "SELECT MAX(sip_detay_adisyon_no) as max_no FROM sip_detay_tbl";
    $result = mssql_query($sql);
    $row = mssql_fetch_assoc($result);
    $new_adisyon = ($row['max_no'] ?? 0) + 1;
    
    // Create new order
    $sql = "INSERT INTO sip_detay_tbl 
            (sip_detay_masa_id, sip_detay_garson_id, sip_detay_adisyon_no, 
             sip_detay_acilis_tarih, sip_detay_masa_durum, sip_detay_kuver_adet,
             sip_detay_tutar, sip_detay_indirim_tutar, sip_detay_alt_adisyon, sip_detay_giris)
            VALUES 
            ('$table_id', '$user_id', '$new_adisyon', 
             GETDATE(), '0', '$kuver', 0, 0, '0', '3')";
    
    if(mssql_query($sql)) {
        echo json_encode(['adisyon_no' => $new_adisyon]);
    } else {
        http_response_code(500);
        echo json_encode(['error' => 'Failed to create order']);
    }
}

function addOrderItem($input) {
    $adisyon_no = $input['adisyon_no'] ?? '';
    $product_id = $input['product_id'] ?? '';
    $quantity = $input['quantity'] ?? 1;
    $portion = $input['portion'] ?? 1;
    $price = $input['price'] ?? 0;
    $notes = $input['notes'] ?? '';
    $user_id = $input['user_id'] ?? '';
    
    if(!$adisyon_no || !$product_id || !$user_id) {
        http_response_code(400);
        echo json_encode(['error' => 'Required fields missing']);
        return;
    }
    
    $total_price = $price * $quantity * $portion;
    
    $sql = "INSERT INTO sip_temp_tbl 
            (sip_temp_adisyon_no, sip_temp_stk_krt_id, sip_temp_miktar, sip_temp_tutar,
             sip_temp_durum, sip_temp_ozellik, sip_temp_alt_id, sip_temp_alt_tip,
             sip_temp_ek_kllnc_tnm_id, sip_temp_ek_kayit_zaman, sip_temp_porsiyon_miktar, sip_temp_sira)
            VALUES 
            ('$adisyon_no', '$product_id', '$quantity', '$total_price',
             '0', '$notes', '0', '0',
             '$user_id', GETDATE(), '$portion', '0')";
    
    if(mssql_query($sql)) {
        // Update order total
        $sql = "UPDATE sip_detay_tbl 
                SET sip_detay_tutar = sip_detay_tutar + $total_price 
                WHERE sip_detay_adisyon_no = '$adisyon_no'";
        mssql_query($sql);
        
        echo json_encode(['success' => true]);
    } else {
        http_response_code(500);
        echo json_encode(['error' => 'Failed to add item']);
    }
}

function sendToKitchen($input) {
    $adisyon_no = $input['adisyon_no'] ?? '';
    
    if(!$adisyon_no) {
        http_response_code(400);
        echo json_encode(['error' => 'Adisyon number required']);
        return;
    }
    
    $sql = "UPDATE sip_temp_tbl 
            SET sip_temp_durum = '1', sip_temp_pda_gonder = '2'
            WHERE sip_temp_adisyon_no = '$adisyon_no' AND sip_temp_durum = '0'";
    
    if(mssql_query($sql)) {
        echo json_encode(['success' => true]);
    } else {
        http_response_code(500);
        echo json_encode(['error' => 'Failed to send to kitchen']);
    }
}

function processPayment($input) {
    $adisyon_no = $input['adisyon_no'] ?? '';
    $amount = $input['amount'] ?? 0;
    $type = $input['type'] ?? '1'; // 1=cash, 2=card, 3=voucher
    
    if(!$adisyon_no || $amount <= 0) {
        http_response_code(400);
        echo json_encode(['error' => 'Invalid payment data']);
        return;
    }
    
    $sql = "INSERT INTO odeme_tbl (odeme_adisyon_no, odeme_tutar, odeme_tip)
            VALUES ('$adisyon_no', '$amount', '$type')";
    
    if(mssql_query($sql)) {
        echo json_encode(['success' => true]);
    } else {
        http_response_code(500);
        echo json_encode(['error' => 'Failed to process payment']);
    }
}

function closeTable($input) {
    $adisyon_no = $input['adisyon_no'] ?? '';
    
    if(!$adisyon_no) {
        http_response_code(400);
        echo json_encode(['error' => 'Adisyon number required']);
        return;
    }
    
    // Check if all items are sent and payment is complete
    $sql = "SELECT COUNT(*) as pending FROM sip_temp_tbl 
            WHERE sip_temp_adisyon_no = '$adisyon_no' AND sip_temp_durum = '0'";
    $result = mssql_query($sql);
    $pending = mssql_fetch_assoc($result)['pending'];
    
    if($pending > 0) {
        http_response_code(400);
        echo json_encode(['error' => 'Cannot close table with pending items']);
        return;
    }
    
    // Close the table
    $sql = "UPDATE sip_detay_tbl 
            SET sip_detay_kapanis_tarih = GETDATE(), sip_detay_masa_durum = '1'
            WHERE sip_detay_adisyon_no = '$adisyon_no'";
    
    if(mssql_query($sql)) {
        echo json_encode(['success' => true]);
    } else {
        http_response_code(500);
        echo json_encode(['error' => 'Failed to close table']);
    }
}
?>