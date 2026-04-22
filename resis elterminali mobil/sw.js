// sw.js - Ana klasörde (login.php ile aynı yerde)
const CACHE_NAME = 'resis-pos-v1';

self.addEventListener('install', event => {
  self.skipWaiting();
});

self.addEventListener('activate', event => {
  event.waitUntil(clients.claim());
});

self.addEventListener('fetch', event => {
  // Şimdilik cache kullanmayalım, sadece PWA olarak kurulsun
  event.respondWith(fetch(event.request));
});