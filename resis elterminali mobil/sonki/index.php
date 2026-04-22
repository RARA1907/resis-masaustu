<?php
// RESIS - Modern Restoran Sistemi
// Ana Sayfa - index.php

// Mevcut bağlantı dosyanızı dahil edin
require_once 'include/content.php';

// Oturum başlat
if (session_status() == PHP_SESSION_NONE) {
    session_start();
}
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>RESIS - Restoran Yönetim Sistemi</title>
    <link rel="stylesheet" href="assets/css/main.css">
</head>
<body>
    <!-- Giriş Ekranı -->
    <div id="loginScreen" class="login-screen">
        <div class="login-card">
            <h2 class="login-title">🍽️ RESIS Giriş</h2>
            <form id="loginForm">
                <div class="form-group">
                    <label class="form-label">Kullanıcı Adı</label>
                    <input type="text" id="username" class="form-input" required autocomplete="username">
                </div>
                <div class="form-group">
                    <label class="form-label">Şifre</label>
                    <input type="password" id="password" class="form-input" required autocomplete="current-password">
                </div>
                <button type="submit" class="login-btn">
                    <span class="btn-text">Giriş Yap</span>
                    <span class="btn-loader hidden">Kontrol ediliyor...</span>
                </button>
            </form>
        </div>
    </div>

    <!-- Salon Seçimi -->
    <div id="salonSelection" class="container hidden">
        <div class="header">
            <h1>🏢 Salon Seçimi</h1>
            <div class="user-info">
                <span>👤 <span id="currentUser"></span></span>
                <button class="logout-btn" onclick="logout()">Çıkış</button>
            </div>
        </div>
        <div class="salon-selector">
            <h2>Çalışmak istediğiniz salonu seçin:</h2>
            <div class="salon-grid" id="salonGrid">
                <div class="loading">
                    <div class="spinner"></div>
                </div>
            </div>
        </div>
    </div>

    <!-- Ana Uygulama -->
    <div id="mainApp" class="container hidden">
        <div class="header">
            <div class="header-left">
                <h1>🍽️ RESIS</h1>
                <span class="version">v2.0</span>
            </div>
            <div class="user-info">
                <span>👤 <span id="headerUser"></span></span>
                <span>🏢 <span id="headerSalon"></span></span>
                <span>📅 <span id="currentDate"></span></span>
                <button class="logout-btn" onclick="logout()">Çıkış</button>
            </div>
        </div>

        <div class="nav-tabs">
            <button class="nav-tab active" onclick="showTab('tables')">🏠 Masalar</button>
            <button class="nav-tab" onclick="showTab('menu')">📋 Menü</button>
            <button class="nav-tab" onclick="showTab('orders')">🛒 Siparişler</button>
            <button class="nav-tab" onclick="showTab('payments')">💳 Ödeme</button>
        </div>

        <div class="content">
            <!-- Masalar Sekmesi -->
            <div id="tables" class="tab-content">
                <div class="section-header">
                    <h2>🏠 <span id="salonName"></span> Masaları</h2>
                    <button class="refresh-btn" onclick="loadTables()">🔄 Yenile</button>
                </div>
                <div class="tables-grid" id="tablesGrid">
                    <div class="loading">
                        <div class="spinner"></div>
                    </div>
                </div>
            </div>

            <!-- Menü Sekmesi -->
            <div id="menu" class="tab-content hidden">
                <h2 style="margin-bottom: 20px;">📋 Kategoriler</h2>
                <div class="categories-grid" id="categoriesGrid">
                    <div class="loading">
                        <div class="spinner"></div>
                    </div>
                </div>
                
                <div id="productsSection" class="hidden">
                    <button class="back-btn" onclick="showCategories()">← Kategorilere Dön</button>
                    <h2 style="margin-bottom: 20px;" id="categoryTitle">Ürünler</h2>
                    <div class="products-grid" id="productsGrid">
                    </div>
                </div>
            </div>

            <!-- Siparişler Sekmesi -->
            <div id="orders" class="tab-content hidden">
                <h2 style="margin-bottom: 20px;">🛒 Masa <span id="selectedTableNumber">-</span> Siparişleri</h2>
                <div id="orderSummary">
                    <p class="empty-state">Önce bir masa seçin</p>
                </div>
            </div>

            <!-- Ödeme Sekmesi -->
            <div id="payments" class="tab-content hidden">
                <h2 style="margin-bottom: 20px;">💳 Ödeme İşlemleri</h2>
                <div id="paymentSection">
                    <p class="empty-state">Ödeme yapılacak sipariş bulunmuyor</p>
                </div>
            </div>
        </div>
    </div>

    <!-- Bildirim -->
    <div id="notification" class="notification">
        <span id="notificationText"></span>
    </div>

    <!-- JavaScript -->
    <script src="assets/js/config.js"></script>
    <script src="assets/js/api.js"></script>
    <script src="assets/js/main.js"></script>
</body>
</html>