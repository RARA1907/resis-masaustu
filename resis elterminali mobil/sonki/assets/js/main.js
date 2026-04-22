// RESIS Main Application Logic
// assets/js/main.js

class RESISApp {
    constructor() {
        this.currentUser = null;
        this.currentSalon = null;
        this.currentTable = null;
        this.currentOrder = [];
        this.tables = {};
        this.categories = [];
        this.products = {};
        this.refreshInterval = null;
        
        this.init();
    }

    init() {
        this.updateCurrentDate();
        this.checkSession();
        this.bindEvents();
        
        // Her 30 saniyede masa durumlarını güncelle
        this.refreshInterval = setInterval(() => {
            if (this.currentSalon) {
                this.loadTables();
            }
        }, 30000);
        
        // Tarih/saat güncelleme
        setInterval(() => this.updateCurrentDate(), 1000);
    }

    bindEvents() {
        // Login form
        const loginForm = document.getElementById('loginForm');
        if (loginForm) {
            loginForm.addEventListener('submit', (e) => this.handleLogin(e));
        }

        // Keyboard shortcuts
        document.addEventListener('keydown', (e) => this.handleKeyboard(e));
    }

    // Session Management
    checkSession() {
        const savedUser = API.getStoredUser();
        const savedSalon = API.getStoredSalon();
        
        if (savedUser && savedSalon) {
            this.currentUser = savedUser;
            this.currentSalon = savedSalon;
            this.showMainApp();
        } else if (savedUser) {
            this.currentUser = savedUser;
            this.showSalonSelection();
        } else {
            this.showLoginScreen();
        }
    }

    // Login Process
    async handleLogin(e) {
        e.preventDefault();
        
        const username = document.getElementById('username').value;
        const password = document.getElementById('password').value;
        const loginBtn = document.querySelector('.login-btn');
        const btnText = document.querySelector('.btn-text');
        const btnLoader = document.querySelector('.btn-loader');
        
        if (!username || !password) {
            showNotification('Kullanıcı adı ve şifre gerekli!', 'error');
            return;
        }
        
        // Loading state
        loginBtn.disabled = true;
        btnText.classList.add('hidden');
        btnLoader.classList.remove('hidden');
        
        try {
            const response = await API.login(username, password);
            
            if (response.success) {
                this.currentUser = response.data.user;
                showNotification('Giriş başarılı!', 'success');
                this.showSalonSelection();
            } else {
                throw new Error(response.message || 'Giriş başarısız');
            }
        } catch (error) {
            showNotification(API.handleApiError(error, 'Giriş yapılırken hata oluştu'), 'error');
        } finally {
            // Reset button state
            loginBtn.disabled = false;
            btnText.classList.remove('hidden');
            btnLoader.classList.add('hidden');
        }
    }

    // Screen Management
    showLoginScreen() {
        document.getElementById('loginScreen').classList.remove('hidden');
        document.getElementById('salonSelection').classList.add('hidden');
        document.getElementById('mainApp').classList.add('hidden');
    }

    async showSalonSelection() {
        document.getElementById('loginScreen').classList.add('hidden');
        document.getElementById('salonSelection').classList.remove('hidden');
        document.getElementById('mainApp').classList.add('hidden');
        
        document.getElementById('currentUser').textContent = this.currentUser.name;
        
        await this.loadSalons();
    }

    async showMainApp() {
        document.getElementById('loginScreen').classList.add('hidden');
        document.getElementById('salonSelection').classList.add('hidden');
        document.getElementById('mainApp').classList.remove('hidden');
        
        document.getElementById('headerUser').textContent = this.currentUser.name;
        document.getElementById('headerSalon').textContent = this.currentSalon.name;
        document.getElementById('salonName').textContent = this.currentSalon.name;
        
        await Promise.all([
            this.loadTables(),
            this.loadCategories()
        ]);
    }

    // Salon Operations
    async loadSalons() {
        try {
            const response = await API.getSalons();
            const salonGrid = document.getElementById('salonGrid');
            
            if (response.success) {
                salonGrid.innerHTML = '';
                response.data.forEach(salon => {
                    const salonCard = this.createSalonCard(salon);
                    salonGrid.appendChild(salonCard);
                });
            }
        } catch (error) {
            showNotification('Salonlar yüklenirken hata oluştu!', 'error');
        }
    }

    createSalonCard(salon) {
        const salonCard = document.createElement('div');
        salonCard.className = 'salon-card';
        salonCard.onclick = () => this.selectSalon(salon);
        
        const occupancyRate = salon.table_count > 0 ? 
            Math.round((salon.occupied_tables / salon.table_count) * 100) : 0;
        
        salonCard.innerHTML = `
            <div class="salon-name">${salon.name}</div>
            <div class="salon-info">
                ${salon.table_count} masa • ${salon.available_tables} boş<br>
                Doluluk: %${occupancyRate}
            </div>
        `;
        
        return salonCard;
    }

    async selectSalon(salon) {
        this.currentSalon = salon;
        API.setStoredSalon(salon);
        showNotification(`${salon.name} salonu seçildi`, 'success');
        await this.showMainApp();
    }

    // Table Operations  
    async loadTables() {
        try {
            const response = await API.getTables(this.currentSalon.id);
            const tablesGrid = document.getElementById('tablesGrid');
            
            if (response.success) {
                this.tables = {};
                tablesGrid.innerHTML = '';
                
                response.data.forEach(table => {
                    this.tables[table.id] = table;
                    const tableCard = this.createTableCard(table);
                    tablesGrid.appendChild(tableCard);
                });
            }
        } catch (error) {
            console.error('Tables loading error:', error);
            document.getElementById('tablesGrid').innerHTML = 
                '<div class="error-message">Masalar yüklenirken hata oluştu</div>';
        }
    }

    createTableCard(table) {
        const tableCard = document.createElement('div');
        tableCard.className = `table-card ${table.status}`;
        tableCard.onclick = () => this.selectTable(table.id);
        
        let timeText = 'Boş';
        if (table.start_time) {
            const startTime = new Date(table.start_time);
            const minutes = Math.floor((Date.now() - startTime.getTime()) / 60000);
            timeText = `${minutes} dk`;
        }
        
        tableCard.innerHTML = `
            ${table.total_amount > 0 ? 
                `<div class="table-total">₺${parseFloat(table.total_amount).toFixed(2)}</div>` : 
                ''
            }
            <div class="table-number">${table.name}</div>
            <div class="table-status">${table.status === 'occupied' ? 'Dolu' : 'Boş'}</div>
            <div class="table-time">${timeText}</div>
        `;
        
        return tableCard;
    }

    async selectTable(tableId) {
        this.currentTable = tableId;
        const table = this.tables[tableId];
        
        document.getElementById('selectedTableNumber').textContent = table.name;
        showNotification(`${table.name} seçildi`, 'success');
        
        // Siparişler sekmesine geç
        this.showTab('orders');
        this.setActiveTab('orders');
        
        await this.loadTableOrders(tableId);
    }

    async loadTableOrders(tableId) {
        const orderSummary = document.getElementById('orderSummary');
        const table = this.tables[tableId];
        
        if (table.status === 'available') {
            orderSummary.innerHTML = `
                <div class="empty-state">
                    <h3>Bu masa henüz açılmamış</h3>
                    <p>Masa açmak için kuver sayısını belirleyin</p>
                    <div style="margin: 20px 0;">
                        <label>Kuver Sayısı:</label>
                        <select id="kuverSayisi" style="margin: 10px; padding: 8px; border-radius: 5px;">
                            ${Array.from({length: 20}, (_, i) => 
                                `<option value="${i + 1}">${i + 1}</option>`
                            ).join('')}
                        </select>
                    </div>
                    <button class="action-btn primary" onclick="app.openTable(${tableId})">
                        Masa Aç
                    </button>
                </div>
            `;
        } else {
            // Mevcut siparişleri yükle
            await this.displayCurrentOrder();
        }
    }

    async openTable(tableId) {
        const kuverSayisi = document.getElementById('kuverSayisi').value;
        
        try {
            const response = await API.request(`tables/${tableId}/open`, {
                method: 'POST',
                body: { kuver_sayisi: kuverSayisi }
            });
            
            if (response.success) {
                showNotification(`Masa ${tableId} açıldı (${kuverSayisi} kuver)`, 'success');
                
                // Masa durumunu güncelle
                this.tables[tableId].status = 'occupied';
                this.tables[tableId].start_time = new Date().toISOString();
                this.tables[tableId].kuver_sayisi = kuverSayisi;
                
                await Promise.all([
                    this.loadTables(),
                    this.displayCurrentOrder()
                ]);
            }
        } catch (error) {
            showNotification('Masa açılırken hata oluştu!', 'error');
        }
    }

    // Menu Operations
    async loadCategories() {
        try {
            const response = await API.getCategories();
            const categoriesGrid = document.getElementById('categoriesGrid');
            
            if (response.success) {
                this.categories = response.data;
                categoriesGrid.innerHTML = '';
                
                response.data.forEach(category => {
                    const categoryCard = this.createCategoryCard(category);
                    categoriesGrid.appendChild(categoryCard);
                });
            }
        } catch (error) {
            console.error('Categories loading error:', error);
        }
    }

    createCategoryCard(category) {
        const categoryCard = document.createElement('div');
        categoryCard.className = 'category-card';
        categoryCard.onclick = () => this.showProducts(category.id, category.name);
        
        categoryCard.innerHTML = `
            <div class="category-name">${category.name}</div>
        `;
        
        return categoryCard;
    }

    async showProducts(categoryId, categoryName) {
        document.getElementById('categoriesGrid').parentElement.classList.add('hidden');
        document.getElementById('productsSection').classList.remove('hidden');
        document.getElementById('categoryTitle').textContent = categoryName;
        
        try {
            const response = await API.getProducts(categoryId);
            const productsGrid = document.getElementById('productsGrid');
            
            if (response.success) {
                this.products[categoryId] = response.data;
                productsGrid.innerHTML = '';
                
                response.data.forEach(product => {
                    const productCard = this.createProductCard(product);
                    productsGrid.appendChild(productCard);
                });
            }
        } catch (error) {
            showNotification('Ürünler yüklenirken hata oluştu!', 'error');
        }
    }

    createProductCard(product) {
        const productCard = document.createElement('div');
        productCard.className = 'product-card';
        
        productCard.innerHTML = `
            <div class="product-name">${product.name}</div>
            <div class="product-price">₺${parseFloat(product.price).toFixed(2)}</div>
            <div class="quantity-controls">
                <button class="quantity-btn" onclick="app.changeQuantity(${product.id}, -1)">-</button>
                <div class="quantity-display" id="qty-${product.id}">1</div>
                <button class="quantity-btn" onclick="app.changeQuantity(${product.id}, 1)">+</button>
            </div>
            <button class="add-btn" onclick="app.addToOrder(${product.id}, '${product.name}', ${product.price})">
                Sepete Ekle
            </button>
        `;
        
        return productCard;
    }

    showCategories() {
        document.getElementById('categoriesGrid').parentElement.classList.remove('hidden');
        document.getElementById('productsSection').classList.add('hidden');
    }

    changeQuantity(productId, change) {
        const qtyElement = document.getElementById(`qty-${productId}`);
        const currentQty = parseInt(qtyElement.textContent);
        const newQty = Math.max(1, currentQty + change);
        qtyElement.textContent = newQty;
    }

    // Order Operations
    addToOrder(productId, productName, price) {
        if (!this.currentTable) {
            showNotification('Önce bir masa seçin!', 'error');
            return;
        }
        
        const table = this.tables[this.currentTable];
        if (table.status !== 'occupied') {
            showNotification('Masa henüz açık değil!', 'error');
            return;
        }
        
        const qty = parseInt(document.getElementById(`qty-${productId}`).textContent);
        
        const orderItem = {
            productId: productId,
            name: productName,
            price: parseFloat(price),
            quantity: qty,
            total: parseFloat(price) * qty
        };
        
        this.currentOrder.push(orderItem);
        showNotification(`${qty} adet ${productName} sepete eklendi`, 'success');
        
        // Miktarı 1'e sıfırla
        document.getElementById(`qty-${productId}`).textContent = '1';
        
        this.displayCurrentOrder();
        this.updateTableTotal();
    }

    async displayCurrentOrder() {
        const orderSummary = document.getElementById('orderSummary');
        
        if (this.currentOrder.length === 0) {
            orderSummary.innerHTML = `
                <div class="empty-state">
                    <p>Henüz sipariş bulunmuyor</p>
                    <button class="action-btn primary" onclick="app.goToMenu()">
                        Sipariş Ver
                    </button>
                </div>
            `;
            return;
        }
        
        const total = this.currentOrder.reduce((sum, item) => sum + item.total, 0);
        
        let orderHTML = `
            <div class="order-summary">
                <h3>Masa ${this.currentTable} - Sipariş Özeti</h3>
        `;
        
        this.currentOrder.forEach((item, index) => {
            orderHTML += `
                <div class="order-item">
                    <div>
                        <strong>${item.name}</strong><br>
                        <small>${item.quantity} adet × ₺${item.price.toFixed(2)}</small>
                    </div>
                    <div>
                        <strong>₺${item.total.toFixed(2)}</strong>
                        <button onclick="app.removeFromOrder(${index})" 
                                style="margin-left: 10px; background: #e74c3c; color: white; border: none; border-radius: 50%; width: 25px; height: 25px; cursor: pointer;">×</button>
                    </div>
                </div>
            `;
        });
        
        orderHTML += `
                <div class="order-total">
                    <strong>Toplam: ₺${total.toFixed(2)}</strong>
                </div>
                <div class="action-buttons">
                    <button class="action-btn primary" onclick="app.sendOrder()">Siparişi Gönder</button>
                    <button class="action-btn secondary" onclick="app.printBill()">Adisyon Yazdır</button>
                    <button class="action-btn success" onclick="app.processPayment()">Ödeme Al</button>
                </div>
            </div>
        `;
        
        orderSummary.innerHTML = orderHTML;
    }

    removeFromOrder(index) {
        this.currentOrder.splice(index, 1);
        this.displayCurrentOrder();
        this.updateTableTotal();
        showNotification('Ürün sepetten çıkarıldı', 'success');
    }

    updateTableTotal() {
        if (this.currentTable && this.tables[this.currentTable]) {
            const total = this.currentOrder.reduce((sum, item) => sum + item.total, 0);
            this.tables[this.currentTable].total_amount = total;
            this.loadTables(); // Masa görünümünü güncelle
        }
    }

    async sendOrder() {
        if (this.currentOrder.length === 0) {
            showNotification('Sepet boş!', 'error');
            return;
        }
        
        try {
            const response = await API.createOrder({
                table_id: this.currentTable,
                items: this.currentOrder,
                user_id: this.currentUser.id
            });
            
            if (response.success) {
                showNotification(`Masa ${this.currentTable} siparişi mutfağa gönderildi!`, 'success');
                this.currentOrder = []; // Sepeti temizle
                this.displayCurrentOrder();
                this.loadTables();
            }
        } catch (error) {
            showNotification('Sipariş gönderilirken hata oluştu!', 'error');
        }
    }

    printBill() {
        if (this.currentOrder.length === 0) {
            showNotification('Sipariş bulunmuyor!', 'error');
            return;
        }
        
        showNotification('Adisyon yazdırılıyor...', 'success');
        // TODO: Yazıcı entegrasyonu
    }

    async processPayment() {
        if (this.currentOrder.length === 0) {
            showNotification('Sipariş bulunmuyor!', 'error');
            return;
        }
        
        const total = this.currentOrder.reduce((sum, item) => sum + item.total, 0);
        
        if (confirm(`₺${total.toFixed(2)} tutarında ödeme alınacak. Onaylıyor musunuz?`)) {
            try {
                const response = await API.processPayment({
                    table_id: this.currentTable,
                    amount: total,
                    payment_type: 'cash'
                });
                
                if (response.success) {
                    // Masayı kapat
                    this.tables[this.currentTable].status = 'available';
                    this.tables[this.currentTable].start_time = null;
                    this.tables[this.currentTable].total_amount = 0;
                    
                    this.currentOrder = [];
                    this.displayCurrentOrder();
                    this.loadTables();
                    showNotification('Ödeme tamamlandı, masa kapatıldı!', 'success');
                }
            } catch (error) {
                showNotification('Ödeme işlemi sırasında hata oluştu!', 'error');
            }
        }
    }

    // Navigation
    goToMenu() {
        this.showTab('menu');
        this.setActiveTab('menu');
    }

    showTab(tabName) {
        document.querySelectorAll('.tab-content').forEach(tab => {
            tab.classList.add('hidden');
        });
        
        document.getElementById(tabName).classList.remove('hidden');
    }

    setActiveTab(tabName) {
        document.querySelectorAll('.nav-tab').forEach(tab => {
            tab.classList.remove('active');
        });
        
        document.querySelector(`[onclick="app.showTab('${tabName}')"]`).classList.add('active');
    }

    // Utilities
    updateCurrentDate() {
        const now = new Date();
        const dateElement = document.getElementById('currentDate');
        if (dateElement) {
            dateElement.textContent = 
                now.toLocaleDateString('tr-TR') + ' ' + now.toLocaleTimeString('tr-TR');
        }
    }

    handleKeyboard(e) {
        // F5 - Refresh tables
        if (e.key === 'F5') {
            e.preventDefault();
            if (this.currentSalon) {
                this.loadTables();
                showNotification('Masalar güncellendi', 'success');
            }
        }
        
        // ESC - Go back
        if (e.key === 'Escape') {
            const productsSection = document.getElementById('productsSection');
            if (!productsSection.classList.contains('hidden')) {
                this.showCategories();
            }
        }
    }

    async logout() {
        if (confirm('Çıkış yapmak istediğinize emin misiniz?')) {
            try {
                await API.logout();
                
                // Clear intervals
                if (this.refreshInterval) {
                    clearInterval(this.refreshInterval);
                }
                
                // Reset state
                this.currentUser = null;
                this.currentSalon = null;
                this.currentTable = null;
                this.currentOrder = [];
                
                showNotification('Çıkış yapıldı', 'success');
                this.showLoginScreen();
                
                // Reset form
                document.getElementById('loginForm').reset();
            } catch (error) {
                console.error('Logout error:', error);
                // Force logout even if API fails
                window.location.reload();
            }
        }
    }
}

// Global notification function
function showNotification(message, type = 'success') {
    const notification = document.getElementById('notification');
    const notificationText = document.getElementById('notificationText');
    
    notificationText.textContent = message;
    notification.className = `notification ${type}`;
    notification.classList.add('show');
    
    setTimeout(() => {
        notification.classList.remove('show');
    }, 3000);
}

// Global app instance
let app;

// Initialize app when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    app = new RESISApp();
    
    // Make it globally available for onclick handlers
    window.app = app;
});

// Global functions for onclick handlers in HTML
window.showTab = function(tabName) {
    app.showTab(tabName);
    app.setActiveTab(tabName);
};

window.logout = function() {
    app.logout();
};