using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bukka.PosIntegration;
using Bukka.PosIntegration.Models;

namespace Bukka.PosIntegration.Examples
{
    /// <summary>
    /// Bukka.PosIntegration DLL kullanım örnekleri
    /// Bu dosyayı projenize kopyalayıp referans olarak kullanabilirsiniz
    /// </summary>
    public class PosIntegrationExamples
    {
        // DLL instance'ı (Singleton - her zaman aynı)
        private readonly BukkaPosIntegration _posIntegration;

        public PosIntegrationExamples()
        {
            _posIntegration = BukkaPosIntegration.Instance;
        }

        #region Örnek 1: Basit Nakit Satış

        /// <summary>
        /// En basit kullanım: Tek ürün, nakit ödeme
        /// </summary>
        public void BasitNakitSatis()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        Name = "Çay",
                        Price = 5.00m,
                        VatRate = 20m,  // %20 KDV
                        Quantity = 1
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.Cash,
                    Amount = 5.00m
                }
            };

            SaleResult result = _posIntegration.ProcessSale(request);

            if (result.Success)
            {
                Console.WriteLine("✅ Satış başarılı!");
            }
            else
            {
                Console.WriteLine($"❌ Hata: {result.Message}");
            }
        }

        #endregion

        #region Örnek 2: Çoklu Ürün Satışı

        /// <summary>
        /// Birden fazla ürün ile satış
        /// </summary>
        public void CokluUrunSatisi()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        Name = "Hamburger Menü",
                        Price = 45.50m,
                        VatRate = 20m,
                        Quantity = 2,
                        PluNo = 1001  // Opsiyonel: PLU numarası
                    },
                    new SaleItem
                    {
                        Name = "Kola",
                        Price = 8.00m,
                        VatRate = 20m,
                        Quantity = 2,
                        PluNo = 2001
                    },
                    new SaleItem
                    {
                        Name = "Patates Kızartması",
                        Price = 12.00m,
                        VatRate = 20m,
                        Quantity = 1
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.Cash,
                    Amount = 119.00m  // (45.50 × 2) + (8.00 × 2) + 12.00
                },
                Note = "Masa 5"  // Opsiyonel: Fiş notu
            };

            SaleResult result = _posIntegration.ProcessSale(request);

            if (result.Success)
            {
                Console.WriteLine($"✅ Satış başarılı! Fiş No: {result.ReceiptNo}");
            }
            else
            {
                Console.WriteLine($"❌ Hata: {result.Message}");
            }
        }

        #endregion

        #region Örnek 3: Kredi Kartı Ödemesi

        /// <summary>
        /// Kredi kartı ile ödeme (POS cevabı beklenir)
        /// </summary>
        public void KrediKartiOdeme()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        Name = "Pizza",
                        Price = 75.00m,
                        VatRate = 20m,
                        Quantity = 1
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.CreditCard,
                    Amount = 75.00m
                }
            };

            // ⚠️ ÖNEMLİ: Bu metod POS cevabı gelene kadar BEKLER (max 30 saniye)
            SaleResult result = _posIntegration.ProcessSale(request);

            if (result.Success && result.PaymentResult?.Approved == true)
            {
                Console.WriteLine("✅ Kart onaylandı!");
                Console.WriteLine($"Onay Kodu: {result.PaymentResult.AuthCode}");
            }
            else
            {
                Console.WriteLine($"❌ Kart reddedildi: {result.Message}");
            }
        }

        #endregion

        #region Örnek 4: İndirimli Satış (Sabit Tutar)

        /// <summary>
        /// 10 TL sabit tutar indirimi
        /// </summary>
        public void IndirimliSatis_SabitTutar()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        Name = "Hamburger Menü",
                        Price = 45.50m,
                        VatRate = 20m,
                        Quantity = 2
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.Cash,
                    Amount = 81.00m  // (45.50 × 2) - 10 TL = 81 TL
                },
                // İndirim bilgileri
                DiscountAmount = 10.00m,        // 10 TL indirim
                DiscountType = 0,               // 0 = Sabit tutar
                DiscountIsSurcharge = false,    // false = İndirim
                DiscountDescription = "Müşteri İndirimi"
            };

            SaleResult result = _posIntegration.ProcessSale(request);

            if (result.Success)
            {
                Console.WriteLine("✅ İndirimli satış başarılı!");
            }
        }

        #endregion

        #region Örnek 5: İndirimli Satış (Yüzde)

        /// <summary>
        /// %10 yüzde indirimi
        /// </summary>
        public void IndirimliSatis_Yuzde()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        Name = "Hamburger Menü",
                        Price = 50.00m,
                        VatRate = 20m,
                        Quantity = 2
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.CreditCard,
                    Amount = 90.00m  // (50.00 × 2) - %10 = 90 TL
                },
                DiscountAmount = 10m,            // %10 indirim
                DiscountType = 1,                // 1 = Yüzde
                DiscountIsSurcharge = false,     // false = İndirim
                DiscountDescription = "Kampanya İndirimi"
            };

            SaleResult result = _posIntegration.ProcessSale(request);

            if (result.Success)
            {
                Console.WriteLine("✅ Yüzde indirimli satış başarılı!");
            }
        }

        #endregion

        #region Örnek 6: Yemek Kartı Ödemesi

        /// <summary>
        /// Yemek kartı ile ödeme
        /// </summary>
        public void YemekKartiOdeme()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        Name = "Öğle Menüsü",
                        Price = 35.00m,
                        VatRate = 10m,  // %10 KDV (yemek)
                        Quantity = 1
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.FoodCard,
                    Amount = 35.00m
                }
            };

            // Yemek kartı da POS cevabı bekler (kart ödemesi gibi)
            SaleResult result = _posIntegration.ProcessSale(request);

            if (result.Success && result.PaymentResult?.Approved == true)
            {
                Console.WriteLine("✅ Yemek kartı ödemesi başarılı!");
            }
        }

        #endregion

        #region Örnek 7: Async Kullanım (UI Thread'i Bloklamamak İçin)

        /// <summary>
        /// UI thread'ini bloklamamak için Task.Run kullanımı
        /// </summary>
        public async Task AsyncSatis()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem
                    {
                        Name = "Hamburger",
                        Price = 50.00m,
                        VatRate = 20m,
                        Quantity = 1
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.CreditCard,
                    Amount = 50.00m
                }
            };

            // UI thread'ini bloklamamak için Task.Run kullan
            SaleResult result = await Task.Run(() => _posIntegration.ProcessSale(request));

            if (result.Success)
            {
                // UI güncellemesi
                Console.WriteLine("✅ Satış başarılı!");
            }
        }

        #endregion

        #region Örnek 8: Gerçek Senaryo - Restoran Otomasyonu

        /// <summary>
        /// Gerçek bir restoran otomasyonu senaryosu
        /// </summary>
        public bool SiparisIsle(Order order, PaymentType paymentType, decimal discountAmount = 0)
        {
            try
            {
                // SaleRequest hazırla
                var request = new SaleRequest
                {
                    Items = order.Items.Select(item => new SaleItem
                    {
                        Name = item.ProductName,
                        Price = item.UnitPrice,
                        VatRate = item.VatRate,
                        Quantity = item.Quantity,
                        PluNo = item.PluNo
                    }).ToList(),
                    Payment = new PaymentInfo
                    {
                        PaymentType = paymentType,
                        Amount = order.TotalAmount - discountAmount
                    },
                    Note = order.Note
                };

                // İndirim varsa ekle
                if (discountAmount > 0)
                {
                    request.DiscountAmount = discountAmount;
                    request.DiscountType = 0;  // Sabit tutar
                    request.DiscountIsSurcharge = false;
                    request.DiscountDescription = "Sipariş İndirimi";
                }

                // POS'a gönder
                SaleResult result = _posIntegration.ProcessSale(request);

                if (result.Success)
                {
                    // Başarılı - veritabanına kaydet
                    SavePaymentToDatabase(order.Id, result);
                    return true;
                }
                else
                {
                    // Hata - logla
                    LogError($"POS hatası: {result.Message}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogError($"POS işlemi hatası: {ex.Message}");
                return false;
            }
        }

        // Yardımcı metodlar (örnek)
        private void SavePaymentToDatabase(int orderId, SaleResult result)
        {
            // Veritabanına kaydetme işlemi
            Console.WriteLine($"Sipariş {orderId} ödemesi kaydedildi.");
        }

        private void LogError(string message)
        {
            // Loglama işlemi
            Console.WriteLine($"HATA: {message}");
        }

        #endregion

        #region Örnek 9: Detaylı Sonuç Kontrolü

        /// <summary>
        /// Sonuç kontrolü ve hata yönetimi
        /// </summary>
        public void DetayliSonucKontrolu()
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>
                {
                    new SaleItem { Name = "Ürün", Price = 100.00m, VatRate = 20m, Quantity = 1 }
                },
                Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.CreditCard,
                    Amount = 100.00m
                }
            };

            SaleResult result = _posIntegration.ProcessSale(request);

            // Başarı kontrolü
            if (result.Success)
            {
                Console.WriteLine("✅ İşlem başarılı!");
                Console.WriteLine($"Fiş No: {result.ReceiptNo ?? "Yok"}");
                Console.WriteLine($"Mesaj: {result.Message}");

                // Ödeme detayları
                if (result.PaymentResult != null)
                {
                    Console.WriteLine($"Ödeme Onaylandı: {result.PaymentResult.Approved}");
                    Console.WriteLine($"Ödeme Tipi: {result.PaymentResult.PaymentType}");
                    
                    if (!string.IsNullOrEmpty(result.PaymentResult.AuthCode))
                    {
                        Console.WriteLine($"Onay Kodu: {result.PaymentResult.AuthCode}");
                    }
                    
                    Console.WriteLine($"Ödeme Mesajı: {result.PaymentResult.Message}");
                }
            }
            else
            {
                Console.WriteLine("❌ İşlem başarısız!");
                Console.WriteLine($"Hata Mesajı: {result.Message}");

                // Ödeme reddi kontrolü
                if (result.PaymentResult != null && !result.PaymentResult.Approved)
                {
                    Console.WriteLine("Kart ödemesi reddedildi!");
                    Console.WriteLine($"Red Mesajı: {result.PaymentResult.Message}");
                }
            }
        }

        #endregion
    }

    #region Yardımcı Sınıflar (Örnek)

    /// <summary>
    /// Örnek Order sınıfı (gerçek projenizde kendi Order sınıfınızı kullanın)
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalAmount { get; set; }
        public string Note { get; set; }
    }

    public class OrderItem
    {
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatRate { get; set; }
        public int Quantity { get; set; }
        public int? PluNo { get; set; }
    }

    #endregion
}
