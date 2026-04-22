# Test Talebi Kontrol Listesi

Bu dosya, test talebi oluşturmadan önce gönderilmesi gereken bilgiler ve
ekleri tek noktada toplamak için hazırlanmıştır.

## Zorunlu Bilgiler

- Unique sürüm: Daha önce test talebi yapılmamış bir sürüm kullanılmalıdır.
- Test talebi içinde sürüm numarası açıkça yazılmalıdır.
- Release Notes paylaşılmalıdır (ilk test talebi hariç).
- İlk test talebinde aşağıdaki dokümanlar paylaşılmalıdır:
  - Kurulum dökümanı
  - Kullanım kılavuzu
  - Product spec.
  - Gereksinim dokümanı
- Yeni özellik varsa, nasıl çalıştığını anlatan gereksinim dokümanı paylaşılmalıdır.
- Uygulamanın kendisi veya indirilebilir linki paylaşılmalıdır.
  - Web uygulaması ise: Link + kullanıcı adı + şifre paylaşılmalıdır.
- 300TR ve X30TR için ayrı test talebi açılmalıdır.
  - Talep subject alanında kablolu/kablosuz entegrasyon olduğu belirtilmelidir.

## Bu Proje İçin Ekler

- Sürüm Bilgisi:
  - RESISFRONT `AssemblyVersion`: 1.0.0.0
  - RESISFRONTDLL `AssemblyVersion`: 1.0.0.0
- Çalıştırma / Kurulum:
  - `RUN_INSTRUCTIONS.md` dosyasını ekleyin.
- Release Notes:
  - `RELEASE_NOTES.md` dosyasını ekleyin.
- Yeni Özellik / Gereksinim:
  - `REQUIREMENTS.md` dosyasını ekleyin (varsa).

