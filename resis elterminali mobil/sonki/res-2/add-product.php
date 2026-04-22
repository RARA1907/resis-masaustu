<?php
require_once 'config/session.php';
require_once 'config/database.php';
checkAuth();

$table_id = $_GET['table_id'] ?? 0;
$bill_no = $_GET['bill_no'] ?? 0;
$category_id = $_GET['category_id'] ?? 0;

// Ürün ekle
if (isset($_POST['add_product'])) {
    $product_id = $_POST['product_id'];
    $quantity = $_POST['quantity'];
    $price = $_POST['price'];
    $total = $price * $quantity;
    
    // Siparişi ekle
    $stmt = $conn->prepare("
        INSERT INTO sip_temp_tbl 
        (sip_temp_adisyon_no, sip_temp_stk_krt_id, sip_temp_miktar, sip_temp_tutar, 
         sip_temp_durum, sip_temp_kat_id, sip_temp_alt_id, sip_temp_alt_tip, 
         sip_temp_porsiyon_miktar, sip_temp_ek_kllnc_tnm_id, sip_temp_ek_kayit_zaman)
        VALUES (?, ?, ?, ?, 0, ?, 0, 0, 1, ?, GETDATE())
    ");
    $stmt->execute([$bill_no, $product_id, $quantity, $total, $category_id, $_SESSION['user_id']]);
    
    // Toplam tutarı güncelle
    $stmt = $conn->prepare("UPDATE sip_detay_tbl SET sip_detay_tutar = sip_detay_tutar + ? WHERE sip_detay_adisyon_no = ?");
    $stmt->execute([$total, $bill_no]);
    
    header("Location: table-detail.php?table_id=$table_id&bill_no=$bill_no");
    exit;
}

// Kategoriler
$stmt = $conn->query("SELECT * FROM kategori WHERE Kategori_Grub = 5 ORDER BY Kategori_sira");
$categories = $stmt->fetchAll();

// Ürünler
$products = [];
if ($category_id > 0) {
    $stmt = $conn->prepare("
        SELECT s.*, t.tbl_kategori_urun_sira_no 
        FROM stk_krt_tbl s
        JOIN tbl_kategori_urun t ON s.stk_krt_id = t.tbl_kategori_urun_urun_id
        WHERE t.tbl_kategori_urun_kat_id = ? AND s.stk_krt_durum = 1
        ORDER BY t.tbl_kategori_urun_sira_no
    ");
    $stmt->execute([$category_id]);
    $products = $stmt->fetchAll();
}
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Ürün Ekle</title>
    <link rel="stylesheet" href="assets/style.css">
</head>
<body>
    <div class="container">
        <div class="header">
            <a href="table-detail.php?table_id=<?= $table_id ?>&bill_no=<?= $bill_no ?>" class="btn btn-secondary">← Geri</a>
            <h2>Ürün Ekle</h2>
        </div>

        <div class="card">
            <h3>Kategoriler</h3>
            <div class="category-grid">
                <?php foreach($categories as $cat): ?>
                    <a href="?table_id=<?= $table_id ?>&bill_no=<?= $bill_no ?>&category_id=<?= $cat['Kategori_id'] ?>" 
                       class="category-btn <?= $category_id == $cat['Kategori_id'] ? 'active' : '' ?>">
                        <?= htmlspecialchars($cat['Kategori_Ad']) ?>
                    </a>
                <?php endforeach; ?>
            </div>
        </div>

        <?php if (count($products) > 0): ?>
            <div class="card">
                <h3>Ürünler</h3>
                <div class="product-grid">
                    <?php foreach($products as $product): ?>
                        <div class="product-card" onclick="selectProduct(<?= $product['stk_krt_id'] ?>, '<?= htmlspecialchars($product['stk_krt_ad']) ?>', <?= $product['stk_krt_satis_fiyat_1'] ?>)">
                            <h4><?= htmlspecialchars($product['stk_krt_ad']) ?></h4>
                            <span class="price">₺<?= number_format($product['stk_krt_satis_fiyat_1'], 2) ?></span>
                        </div>
                    <?php endforeach; ?>
                </div>
            </div>

            <div id="addModal" class="modal" style="display:none">
                <div class="modal-content">
                    <h3 id="productName"></h3>
                    <form method="POST">
                        <input type="hidden" name="product_id" id="productId">
                        <input type="hidden" name="price" id="productPrice">
                        
                        <div class="form-group">
                            <label>Miktar:</label>
                            <input type="number" name="quantity" value="1" min="1" max="99" class="form-control">
                        </div>
                        
                        <div class="modal-buttons">
                            <button type="button" onclick="closeModal()" class="btn btn-secondary">İptal</button>
                            <button type="submit" name="add_product" class="btn btn-primary">Ekle</button>
                        </div>
                    </form>
                </div>
            </div>
        <?php endif; ?>
    </div>

    <script>
        function selectProduct(id, name, price) {
            document.getElementById('productId').value = id;
            document.getElementById('productName').textContent = name;
            document.getElementById('productPrice').value = price;
            document.getElementById('addModal').style.display = 'flex';
        }
        
        function closeModal() {
            document.getElementById('addModal').style.display = 'none';
        }
    </script>
</body>
</html>