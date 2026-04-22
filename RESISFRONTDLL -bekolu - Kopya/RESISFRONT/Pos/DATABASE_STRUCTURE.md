# Veritabanı Yapısı - POS Entegrasyonu

## Kullanılan Tablolar

### 1. `sip_detay_tbl` (Adisyon Detay Tablosu)
**Kullanılan Kolonlar:**
- `sip_detay_adisyon_no` - Adisyon numarası (ana key, WHERE koşulu)
- `sip_detay_masa_id` - Masa ID (masa_tbl ile join)
- `sip_detay_tutar` - Toplam tutar
- `sip_detay_indirim_tutar` - İndirim tutarı

**Kullanım:**
```sql
SELECT masa_ad, sip_detay_tutar, sip_detay_indirim_tutar 
FROM sip_detay_tbl 
INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
WHERE sip_detay_adisyon_no = @adisyon
```

---

### 2. `masa_tbl` (Masa Tablosu)
**Kullanılan Kolonlar:**
- `masa_id` - Masa ID (sip_detay_tbl ile join)
- `masa_ad` - Masa adı (POS'a gönderilecek)

**Kullanım:**
- `sip_detay_tbl` ile INNER JOIN

---

### 3. `sip_temp_tbl` (Sipariş Geçici Tablosu - Ürün Detayları)
**Kullanılan Kolonlar:**
- `sip_temp_adisyon_no` - Adisyon numarası (WHERE koşulu)
- `sip_temp_stk_krt_id` - Stok kartı ID (stk_krt_tbl ile join)
- `sip_temp_tutar` - Ürün tutarı (SUM ile toplanıyor)

**Kullanım:**
```sql
-- Diptutar hesaplama
SELECT SUM(sip_temp_tutar) AS tutar 
FROM sip_detay_tbl 
INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
WHERE sip_detay_adisyon_no = @adisyon
```

---

### 4. `stk_krt_tbl` (Stok Kartı Tablosu)
**Kullanılan Kolonlar:**
- `stk_krt_id` - Stok kartı ID (sip_temp_tbl ile join)
- `stk_krt_fatura_tip` - Fatura tipi (YEMEK BEDELİ, ALKOLLÜ İÇECEK, vb.)

**Kullanım:**
```sql
-- Fatura tipine göre gruplu ürünler
SELECT SUM(sip_temp_tutar) AS tutar, stk_krt_fatura_tip 
FROM sip_detay_tbl 
INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
WHERE sip_detay_adisyon_no = @adisyon 
GROUP BY stk_krt_fatura_tip 
ORDER BY stk_krt_fatura_tip DESC
```

---

## Veri Akışı

### Adım 1: Adisyon Üst Bilgileri
```
sip_detay_tbl → masa_tbl
Çıktı:
- Masa adı (masa_ad)
- Toplam tutar (sip_detay_tutar)
- İndirim tutarı (sip_detay_indirim_tutar)
```

### Adım 2: Ürünler - Fatura Tipine Göre Gruplu
```
sip_detay_tbl → sip_temp_tbl → stk_krt_tbl
GROUP BY stk_krt_fatura_tip
Çıktı:
- Fatura tipi (YEMEK BEDELİ, ALKOLLÜ İÇECEK, vb.)
- Toplam tutar (SUM(sip_temp_tutar))
```

### Adım 3: Diptutar Kontrolü
```
sip_detay_tbl → sip_temp_tbl → stk_krt_tbl
SUM(sip_temp_tutar)
Çıktı:
- Diptutar (ürünlerin toplamı)
- Eğer toplam tutar > diptutar ise → Fark "YEMEK BEDELİ" kategorisine eklenir
```

---

## Fatura Tipleri ve Departman/KDV Mapping

| Fatura Tipi | Department ID | KDV % |
|-------------|---------------|-------|
| YEMEK BEDELİ | 1 | 10 |
| ALKOLSUZ İÇECEK | 2 | 10 |
| ALKOLLÜ İÇECEK | 3 | 20 |
| NARGİLE | 4 | 20 |

---

## Önemli Notlar

1. **Eksik Fark Mantığı:**
   - `sip_detay_tutar` (toplam) > `SUM(sip_temp_tutar)` (diptutar) ise
   - Fark "YEMEK BEDELİ" kategorisine eklenir
   - Bu, ek ücretler (servis ücreti, kuver, vb.) için kullanılır

2. **E-Fatura Eşiği:**
   - Net toplam (toplam - indirim) >= 9900 TL ise
   - E-fatura modu aktif olur
   - Müşteri bilgileri zorunlu hale gelir

3. **Varsayılan Ödeme:**
   - Şu an varsayılan olarak "Nakit" (Cash) gönderiliyor
   - Gerçek ödeme tipi veritabanından alınmalı (sip_detay_hesap_kapat kolonu)

---

## Veritabanı Kontrol Listesi

✅ `sip_detay_tbl` tablosu var mı?
✅ `sip_detay_adisyon_no` kolonu var mı?
✅ `sip_detay_tutar` kolonu var mı?
✅ `sip_detay_indirim_tutar` kolonu var mı?
✅ `sip_detay_masa_id` kolonu var mı?

✅ `masa_tbl` tablosu var mı?
✅ `masa_id` kolonu var mı?
✅ `masa_ad` kolonu var mı?

✅ `sip_temp_tbl` tablosu var mı?
✅ `sip_temp_adisyon_no` kolonu var mı?
✅ `sip_temp_stk_krt_id` kolonu var mı?
✅ `sip_temp_tutar` kolonu var mı?

✅ `stk_krt_tbl` tablosu var mı?
✅ `stk_krt_id` kolonu var mı?
✅ `stk_krt_fatura_tip` kolonu var mı?

---

## Test Sorguları

### Adisyon var mı kontrol et:
```sql
SELECT * FROM sip_detay_tbl WHERE sip_detay_adisyon_no = 'ADISYON123'
```

### Adisyon ürünleri:
```sql
SELECT * FROM sip_temp_tbl WHERE sip_temp_adisyon_no = 'ADISYON123'
```

### Fatura tipleri:
```sql
SELECT DISTINCT stk_krt_fatura_tip FROM stk_krt_tbl
```

