# Gereksinim Dokümanı (Yeni Özellikler)

Bu doküman, yeni eklenen özelliklerin nasıl çalıştığını özetlemek için hazırlanmıştır.

## POS İndirim (Adjust) Gönderimi

- İndirim tutarı `txtIndirimTutar` alanından alınır.
- POS’a sepet `adjust` alanı ile iletilir.
- Fişte **“INDIRIM”** satırı olarak görünür.
- İndirim tutarı ürünlerden ayrıca düşülmez.

## Fiş Notu Gönderimi

- Fiş notu `txtFisNot` alanından alınır.
- POS’a `note` alanı olarak iletilir.
- Fiş üzerinde not satırı olarak görünür.

## Fiş İptal

- Fiş iptal işlemi `CancelReceipt()` çağrısı ile yapılır.
- Başarılı/başarısız mesaj POS cevabına göre kullanıcıya gösterilir.

