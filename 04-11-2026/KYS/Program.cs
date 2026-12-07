using KYS.Application;
using KYS.Entity.Classes;
using KYS.Exceptions;
using KYS.Service;
using System.Globalization;
using System.Text;

namespace KYS
{
    internal class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            var service = new KutuphaneService();
            MenuIslemleri.OrnekVerileriYukle(service);
            while (true)
            {
                MenuyuGoster(service.GeriAlinabilirİslemSayisi());
                string secim = (Console.ReadLine() ?? "").Trim();
                if (secim == "0") break;
                try
                {
                    switch (secim)
                    {
                        case "1":
                            MenuIslemleri.ListeYazdir("Materyaller",
                        service.TumMateryaller()); break;
                        case "2": MenuIslemleri.MateryalEkle(service); break;
                        case "3": MenuIslemleri.UyeEkle(service); break;
                        case "4":
                            MenuIslemleri.ListeYazdir("Üyeler", service.TumUyeler());
                            break;
                        case "5": MenuIslemleri.OduncVer(service); break;
                        case "6": MenuIslemleri.IadeAl(service); break;
                        case "7": MenuIslemleri.RezervasyonYap(service); break;
                        case "8": MenuIslemleri.MateryalAra(service); break;
                        case "9": MenuIslemleri.RaporlariGoster(service); break;
                        case "10": MenuIslemleri.BorcOde(service); break;
                        case "11": MenuIslemleri.SonIslemiGeriAl(service); break;
                        default:
                            MenuIslemleri.Renkli("Geçersiz seçim.", ConsoleColor.Yellow);
                            break;
                    }
                }
                // Özelden genele doğru sıralama önemli!
                catch (KayitBulunamadiException ex)
                {
                    MenuIslemleri.Renkli($"Bulunamadı: {ex.Message}", ConsoleColor.Red);
                    Console.WriteLine("İpucu: ID'leri listeleme menülerinden görebilirsiniz.");
                }
                catch (KutuphaneException ex)
                {
                    MenuIslemleri.Renkli($"İşlem reddedildi: {ex.Message}", ConsoleColor.Red);
                }
                catch (ArgumentException ex)
                {
                    MenuIslemleri.Renkli($"Geçersiz veri: {ex.Message}", ConsoleColor.Red);
                }
                catch (InvalidOperationException ex)
                {
                    MenuIslemleri.Renkli(ex.Message, ConsoleColor.Yellow);
                }
                catch (Exception ex)
                {
                    MenuIslemleri.Renkli($"Beklenmeyen hata: {ex.Message}",
                    ConsoleColor.DarkRed);
                }
                finally
                {
                    Console.Write("\nDevam etmek için Enter'a basın...");
                    Console.ReadLine();
                }
            }
            Console.WriteLine("Güle güle!");
        }
        private static void MenuyuGoster(int geriAlinabilir)
        {
            Console.Clear();
            MenuIslemleri.Renkli("========== KÜTÜPHANE YÖNETİM SİSTEMİ ==========",
            ConsoleColor.Cyan);
            Console.WriteLine(" 1) Materyalleri listele 7) Rezervasyon yap");
            Console.WriteLine(" 2) Materyal ekle 8) Materyal ara");
            Console.WriteLine(" 3) Üye ekle 9) Raporlar");
            Console.WriteLine(" 4) Üyeleri listele 10) Borç öde");
            Console.WriteLine($" 5) Ödünç ver 11) Son işlemi gerial({geriAlinabilir})");
            Console.WriteLine(" 6) İade al 0) Çıkış");
            Console.Write("\nSeçiminiz: ");
        }
        
    }
}