using KYS.Entity.Classes;
using KYS.Service;
using System.Globalization;

namespace KYS.Application
{
    public class MenuIslemleri
    {

        public static void MateryalEkle(KutuphaneService service)
        {
            Console.WriteLine("Tür: 1) Kitap 2) Dergi 3) DVD");
            int tur = SayiSor("Seçim: ", 1, 3);
            string baslik = MetinSor("Başlık: ");
            int yil = SayiSor("Yayın yılı: ");
            Materyal yeni;
            switch (tur)
            {
                case 1:
                    string yazar = MetinSor("Yazar: ");
                    string isbn = MetinSor("ISBN (13 hane): ");
                    int sayfa = SayiSor("Sayfa sayısı: ");
                    yeni = new Kitap(isbn, sayfa, yazar, 1, baslik, yil);
                    break;
                default:
                    yeni = new DVD(SayiSor("Süre (dakika): "), 1, baslik, yil);
                    break;
            }
            service.MateryalEkle(yeni);
            Basarili($"Eklendi: {yeni}");
        }
        public static void UyeEkle(KutuphaneService servis)
        {
            Console.WriteLine("Tip: 1) Öğrenci 2) Öğretmen");
            int tip = SayiSor("Seçim: ", 1, 2);
            string ad = MetinSor("Ad soyad: ");
            string email = MetinSor("E-posta: ");
            Uyeler uye = tip == 1 ? new Uyeler(ad, email) : new OgretmenUye(ad, email);
            servis.UyeEkle(uye);
            Basarili($"Eklendi: {uye}");
        }
        public static void OduncVer(KutuphaneService servis)
        {
            int materyalId = SayiSor("Materyal ID: ");
            int uyeId = SayiSor("Üye ID: ");
            DateTime sonIade = servis.OduncVer(materyalId, uyeId);
            Basarili($"Ödünç verildi. Son iade tarihi: {sonIade:dd.MM.yyyy}");
        }
        public static void IadeAl(KutuphaneService servis)
        {
            int materyalId = SayiSor("Materyal ID: ");
            DateTime tarih = TarihSor("İade tarihi");
            var (gecikme, ucret, siradaki) = servis.IadeAl(materyalId, tarih);
            if (gecikme == 0)
                Basarili("Zamanında iade edildi.");
            else if (ucret == 0)
                Renkli($"{gecikme} gün gecikme, tolerans süresinde olduğu için ücret alınmadı.", ConsoleColor.Yellow);
            else
                Renkli($"{gecikme} gün gecikme. Gecikme ücreti: {ucret:N2} TL (üyenin borcuna eklendi).", ConsoleColor.Yellow);
            if (siradaki != null)
                Renkli($"Bilgi: Bu materyal rezervasyon sırasındaki {siradaki.AdSoyad} için ayrıldı.", ConsoleColor.Cyan);
        }
        public static void RezervasyonYap(KutuphaneService servis)
        {
            ListeYazdir("Materyaller", servis.TumMateryaller());
            int materyalId = SayiSor("Materyal ID: ");
            ListeYazdir("Üyeler", servis.TumUyeler());
            int uyeId = SayiSor("Üye ID: ");
            int sira = servis.RezervasyonYap(materyalId, uyeId);
            Basarili($"Rezervasyon alındı. Sıradaki yeri: {sira}");
        }
        public static void MateryalAra(KutuphaneService servis)
        {
            string kelime = MetinSor("Aranacak kelime (başlık/yazar): ");
            ListeYazdir($"'{kelime}' için sonuçlar", servis.MateryalBul(kelime));
        }
        public static void RaporlariGoster(KutuphaneService servis)
        {
            DateTime tarih = TarihSor("Rapor tarihi");
            ListeYazdir("Gecikmiş materyaller",
            servis.GecikmisMateryalBul(tarih));
            ListeYazdir("Borçlu üyeler", servis.BorcluUyelerBul());
            Renkli("\n--- Türe göre materyal sayıları ---", ConsoleColor.Cyan);
            foreach (KeyValuePair<string, int> cift in servis.MateryalSayilari())
                Console.WriteLine($" {cift.Key,-6}: {cift.Value}");

            ListeYazdir("Rezervasyon sıraları", servis.RezervasyonOzeti());
            ListeYazdir("İşlem geçmişi (en yeni üstte)", servis.IslemGecmisi());
        }
        public static void BorcOde(KutuphaneService servis)
        {
            int uyeId = SayiSor("Üye ID: ");
            decimal tutar = Sor("Ödenecek tutar (TL): ", s => decimal.Parse(s));
            servis.BorcOde(uyeId, tutar);
            Basarili("Ödeme alındı.");
        }
        public static void SonIslemiGeriAl(KutuphaneService servis)
        {
            string aciklama = servis.SonIslemiGeriAl();
            Basarili($"Geri alındı: {aciklama}");
        }
        public static T Sor<T>(string mesaj, Func<string, T> donustur)
        {
            while (true)
            {
                Console.Write(mesaj);
                string giris = Console.ReadLine() ?? "";
                try
                {

                    return donustur(giris);
                }
                catch (FormatException)
                {
                    Renkli(" Geçersiz biçim, lütfen tekrar deneyin.",
                    ConsoleColor.Yellow);
                }
                catch (OverflowException)
                {
                    Renkli(" Sayı çok büyük ya da çok küçük.",
                    ConsoleColor.Yellow);
                }
                catch (ArgumentException ex)
                {
                    Renkli(" " + ex.Message, ConsoleColor.Yellow);
                }
            }
        }
        public static int SayiSor(string mesaj, int min = int.MinValue, int max
        = int.MaxValue) =>
        Sor(mesaj, s =>
        {
            int sayi = int.Parse(s);
            if (sayi < min || sayi > max)
                throw new ArgumentException($"Değer {min}-{max} aralığında olmalı.");
            return sayi;
        });
        public static string MetinSor(string mesaj) =>
        Sor(mesaj, s => string.IsNullOrWhiteSpace(s)
        ? throw new ArgumentException("Bu alan boş bırakılamaz.")
        : s.Trim());
        public static DateTime TarihSor(string mesaj) =>
        Sor(mesaj + " (gg.aa.yyyy, boş = bugün): ", s =>
        string.IsNullOrWhiteSpace(s)
        ? DateTime.Today
        : DateTime.ParseExact(s.Trim(), "dd.MM.yyyy",
        CultureInfo.InvariantCulture));
        public static void ListeYazdir<T>(string baslik, List<T> liste)
        {
            Renkli($"\n--- {baslik} ({liste.Count}) ---", ConsoleColor.Cyan);
            if (liste.Count == 0)
            {
                Console.WriteLine(" (kayıt yok)");
                return;
            }
            foreach (T eleman in liste)
                Console.WriteLine(" " + eleman);
        }
        public static void Renkli(string mesaj, ConsoleColor renk)
        {
            ConsoleColor eski = Console.ForegroundColor;
            Console.ForegroundColor = renk;
            Console.WriteLine(mesaj);
            Console.ForegroundColor = eski;
        }
        public static void Basarili(string mesaj) => Renkli(mesaj,
        ConsoleColor.Green);

        public static void OrnekVerileriYukle(KutuphaneService service)
        {
            service.MateryalEkle(new Kitap("978 - 975 - 07 - 1938 - 7", 687, "Fyodor Dostoyevski", null, "Suç ve Ceza", 1866));
            service.MateryalEkle(new Kitap("9789753638029", 160, "Sabahattin Ali", null, "Kürk Mantolu Madonna", 1943));
            service.MateryalEkle(new Kitap("9780132350884", 464, "Robert C. Martin", null, "Clean Code", 2008));
            //service.MateryalEkle(new Dergi("Bilim ve Teknik", 2025, 709));
            service.MateryalEkle(new DVD(780, null, "Cosmos", 1980));
            service.UyeEkle(new Uyeler("Ayşe Yılmaz", "ayse@okul.edu.tr"));
            service.UyeEkle(new Uyeler("Mehmet Demir", "mehmet@okul.edu.tr"));
            service.UyeEkle(new OgretmenUye("Zeynep Kaya", "zeynep@okul.edu.tr"));
            service.GecmisIslemleriTemizle(); // örnek veriler geri alınamasın
        }

    }
}
