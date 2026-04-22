// RESIS JavaScript API Client
// assets/js/api.js

class RESIS_API {
    constructor(baseURL = 'api') {
        this.baseURL = baseURL;
        this.token = localStorage.getItem('resis_token');
    }

    async request(endpoint, options = {}) {
        const url = `${this.baseURL}/${endpoint.replace(/^\//, '')}`;
        
        const headers = {
            'Content-Type': 'application/json',
            ...options.headers
        };

        // Token varsa ekle
        if (this.token) {
            headers['Authorization'] = `Bearer ${this.token}`;
        }

        const config = {
            ...options,
            headers,
            credentials: 'same-origin' // Session cookies için
        };

        // POST/PUT istekleri için body'yi JSON'a çevir
        if (options.body && typeof options.body === 'object') {
            config.body = JSON.stringify(options.body);
        }

        try {
            const response = await fetch(url, config);
            const data = await response.json();

            // Hata kontrolü
            if (!response.ok) {
                throw new Error(data.message || `HTTP ${response.status}`);
            }

            return data;
        } catch (error) {
            console.error('API Request Error:', error);
            throw error;
        }
    }

    // Auth endpoints
    async login(username, password) {
        try {
            const response = await this.request('auth/login', {
                method: 'POST',
                body: { username, password }
            });

            if (response.success && response.data.token) {
                this.token = response.data.token;
                localStorage.setItem('resis_token', this.token);
                localStorage.setItem('resis_user', JSON.stringify(response.data.user));
            }

            return response;
        } catch (error) {
            throw new Error(error.message || 'Giriş yapılırken hata oluştu');
        }
    }

    async logout() {
        try {
            await this.request('auth/logout', { method: 'POST' });
        } catch (error) {
            console.warn('Logout request failed:', error);
        } finally {
            // Local storage'ı temizle
            this.token = null;
            localStorage.removeItem('resis_token');
            localStorage.removeItem('resis_user');
            localStorage.removeItem('resis_salon');
        }
    }

    // Salon endpoints
    async getSalons() {
        return this.request('salons');
    }

    async getSalonStats(salonId) {
        return this.request(`salons/${salonId}/stats`);
    }

    // Table endpoints
    async getTables(salonId) {
        return this.request(`tables/${salonId}`);
    }

    async getTableDetails(tableId) {
        return this.request(`tables/detail/${tableId}`);
    }

    // Menu endpoints
    async getCategories() {
        return this.request('categories');
    }

    async getProducts(categoryId) {
        return this.request(`products/${categoryId}`);
    }

    // Order endpoints
    async createOrder(orderData) {
        return this.request('orders', {
            method: 'POST',
            body: orderData
        });
    }

    async getOrder(orderId) {
        return this.request(`orders/${orderId}`);
    }

    async updateOrder(orderId, updates) {
        return this.request(`orders/${orderId}`, {
            method: 'PUT',
            body: updates
        });
    }

    async deleteOrderItem(itemId) {
        return this.request(`orders/items/${itemId}`, {
            method: 'DELETE'
        });
    }

    async sendOrder(orderId) {
        return this.request(`orders/${orderId}/send`, {
            method: 'POST'
        });
    }

    // Payment endpoints
    async processPayment(paymentData) {
        return this.request('payments', {
            method: 'POST',
            body: paymentData
        });
    }

    async getPaymentMethods() {
        return this.request('payments/methods');
    }

    // Utility methods
    getStoredUser() {
        const userData = localStorage.getItem('resis_user');
        return userData ? JSON.parse(userData) : null;
    }

    getStoredSalon() {
        const salonData = localStorage.getItem('resis_salon');
        return salonData ? JSON.parse(salonData) : null;
    }

    setStoredSalon(salon) {
        localStorage.setItem('resis_salon', JSON.stringify(salon));
    }

    isAuthenticated() {
        return !!this.token && !!this.getStoredUser();
    }

    // Error handling helper
    handleApiError(error, fallbackMessage = 'Bir hata oluştu') {
        console.error('API Error:', error);
        
        let message = fallbackMessage;
        
        if (error.message) {
            message = error.message;
        } else if (typeof error === 'string') {
            message = error;
        }

        // Auth error handling
        if (error.message && error.message.includes('401')) {
            message = 'Oturum süresi dolmuş, lütfen tekrar giriş yapın';
            this.logout();
            window.location.reload();
            return;
        }

        return message;
    }
}

// Global API instance
window.API = new RESIS_API();

// Utility functions for API calls with error handling
window.apiCall = async function(apiMethod, ...args) {
    try {
        const response = await apiMethod.apply(window.API, args);
        return response;
    } catch (error) {
        const message = window.API.handleApiError(error);
        showNotification(message, 'error');
        throw error;
    }
};

// Network status monitoring
window.addEventListener('online', () => {
    showNotification('İnternet bağlantısı tekrar kuruldu', 'success');
});

window.addEventListener('offline', () => {
    showNotification('İnternet bağlantısı kesildi', 'error');
});

// Request interceptor for debugging (development only)
if (typeof APP_DEBUG !== 'undefined' && APP_DEBUG) {
    const originalRequest = RESIS_API.prototype.request;
    RESIS_API.prototype.request = function(...args) {
        console.log('API Request:', args[0], args[1]);
        return originalRequest.apply(this, args).then(response => {
            console.log('API Response:', response);
            return response;
        });
    };
}