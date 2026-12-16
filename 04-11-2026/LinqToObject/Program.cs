using System.Text;

namespace LinqToObject
{

    internal class Program
    {

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //List<string> list = new() { "Bursa", "Isparta", "Çanakkala", "Ankara", "Adana", "Malatya", "İstanbul" };
            //List<int> listN = new() { 1, 2, 3, 4, 5 };
            //HashSet<string> set = new() { "Elma", "Armut", "Kivi", "Elma" };
            //Dictionary<int, double> dict = new() { [1] = 45.6, [2] = 98.78, [1] = 78.4 };

            //Console.WriteLine(string.Join(", ", dict));
            //// Sırayla dolaşılabilir
            //// IEnumerable<T> enumerable = list.GetEnumerator();

            //foreach (var eleman in list)
            //{
            //    Console.WriteLine(eleman);
            //}

            //// aşağıdaki gibi çevrilir

            ////using (IEnumerable<string> imlec = list.GetEnumerator())
            ////{
            ////    while (imlec.MoveNext())
            ////    {
            ////        string e = imlec.Current;
            ////        Console.WriteLine(e);
            ////    }
            ////}

            //// Language Integrated Query  => Dil içerisinde sorgu / Dil tümleşik sorgu

            //var aStart = list.Where(x => x.EndsWith("a")).OrderBy(x => x).ToList();
            //List<string> aileBitenler = new List<string>();
            //foreach (var e in list)
            //{
            //    if (e.EndsWith("a"))
            //    {
            //        aileBitenler.Add(e);
            //    }
            //}

            //Console.WriteLine(string.Join(", ", aStart));



            //Insan i = new Insan(5, "Murtaza", "Soykan",'E',25);
            //Insan i1 = new Insan(1, "Mehmet", "Soykan", 'E',32);
            //Insan i2 = new Insan(8, "Elif", "Soykan", 'K',20);
            //Insan i3 = new Insan(12, "Nursena", "Soykan", 'K',45);
            //Insan i4= new Insan(14, "Haydar", "Soykan", 'E',65);
            //Insan i5 = new Insan(2, "Cem", "Soykan", 'E',12);
            //Insan i6 = new Insan(3, "Şukufe", "Soykan", 'K',8);
            //Insan i7 = new Insan(7, "Polat", "Soykan", 'E',75);
            //Insan i8 = new Insan(6, "Kezban", "Soykan", 'K',40);
            //Insan i9 = new Insan(5, "Yakup", "Soykan", 'E',29);

            //List<Insan> insanlar = new() { i,i1,i2,i3,i4,i5,i6,i7,i8,i9 };

            //Console.WriteLine(string.Join("\n",insanlar));
            //Console.WriteLine("=====================");
            //var kadinlar = insanlar.Where(i => i.Cinsiyet == 'K').OrderBy(i => i.SiraNo).ToList();
            //Console.WriteLine(string.Join("\n", kadinlar));

            //var erkekler = insanlar.Where(i => i.Cinsiyet != 'K').OrderByDescending(i => i.Name).Select(i => i.Name).ToList();
            //Console.WriteLine(string.Join("\n", erkekler));

            //var filtreli = insanlar.Filtrele(x => x.Name.StartsWith("M")).Select(x=>x.Name);
            //Console.WriteLine("=====================");
            //Console.WriteLine(string.Join("\n", filtreli));

            //var erkek = from ins in insanlar 
            //            where i.Cinsiyet=='E' 
            //            orderby i.SiraNo descending
            //            select i;
            //Console.WriteLine(insanlar.Count);
            //Console.WriteLine(insanlar.Sum(i=>i.SiraNo));
            //Console.WriteLine(insanlar.Sum(i=>i.Yas));
            //Console.WriteLine(insanlar.Max(i=>i.Yas));
            //Console.WriteLine(insanlar.Min(i=>i.Yas));
            //Console.WriteLine(insanlar.Average(i=>i.Yas));
            //int sayi = 16;
            //int sayi2 = 17;
            //int sayi3 = 18;
            //int sayi4 = 20;
            //List<int> numbers = new() { 5, 9, 8, 3, sayi, sayi2, sayi3, sayi4 };
            //int bolen = 2;
            //var ciftSayilar = numbers.Where(x => x % bolen == 0);
            //sayi4 = 7;
            //sayi2 = 22;
            //bolen = 3;
            //Console.WriteLine(string.Join(", ", ciftSayilar));

            //Console.WriteLine(string.Join(", ", numbers));

            //            List<Product> products = new()
            //{
            //    new Product { Name = "Kablosuz Mekanik Klavye", Category = "Elektronik", Price = 2450.00m, Stock = 14 },
            //    new Product { Name = "Ergonomik Oyuncu Faresi", Category = "Elektronik", Price = 1125.50m, Stock = 23 },
            //    new Product { Name = "27 İnç IPS Monitör", Category = "Elektronik", Price = 7890.00m, Stock = 8 },
            //    new Product { Name = "USB-C Çoklayıcı Hub", Category = "Elektronik", Price = 640.75m, Stock = 41 },
            //    new Product { Name = "Gürültü Önleyici Kulaklık", Category = "Elektronik", Price = 3299.90m, Stock = 19 },
            //    new Product { Name = "Taşınabilir 1TB SSD", Category = "Elektronik", Price = 2875.00m, Stock = 320 },
            //    new Product { Name = "Akıllı Masa Lambası", Category = "Ev & Yaşam", Price = 890.25m, Stock = 27 },
            //    new Product { Name = "Paslanmaz Çelik Termos", Category = "Ev & Yaşam", Price = 710.00m, Stock = 54 },
            //    new Product { Name = "Döküm Demir Tava", Category = "Ev & Yaşam", Price = 1480.00m, Stock = 11 },
            //    new Product { Name = "Seramik Kahve Demliği", Category = "Ev & Yaşam", Price = 535.40m, Stock = 36 },
            //    new Product { Name = "Keten Masa Örtüsü", Category = "Ev & Yaşam", Price = 960.00m, Stock = 17 },
            //    new Product { Name = "Bambu Saklama Kutusu", Category = "Ev & Yaşam", Price = 345.90m, Stock = 63 },
            //    new Product { Name = "Sırt Çantası 25L", Category = "Spor & Outdoor", Price = 1650.00m, Stock = 22 },
            //    new Product { Name = "Su Geçirmez Yağmurluk", Category = "Spor & Outdoor", Price = 1890.50m, Stock = 15 },
            //    new Product { Name = "Koşu Ayakkabısı", Category = "Spor & Outdoor", Price = 2740.00m, Stock = 29 },
            //    new Product { Name = "Deri Cüzdan", Category = "Hobi & Ofis", Price = 580.00m, Stock = 47 },
            //    new Product { Name = "Polarize Güneş Gözlüğü", Category = "Spor & Outdoor", Price = 1320.00m, Stock = 12 },
            //    new Product { Name = "Yoga Matı 6mm", Category = "Spor & Outdoor", Price = 495.00m, Stock = 38 },
            //    new Product { Name = "Ayarlanabilir Dambıl Seti", Category = "Spor & Outdoor", Price = 3650.00m, Stock = 7 },
            //    new Product { Name = "Kamp Çadırı 3 Kişilik", Category = "Spor & Outdoor", Price = 4950.00m, Stock = 6 },
            //    new Product { Name = "Katlanabilir Kamp Sandalyesi", Category = "Spor & Outdoor", Price = 825.00m, Stock = 31 },
            //    new Product { Name = "Bisiklet Kaskı", Category = "Spor & Outdoor", Price = 1210.00m, Stock = 18 },
            //    new Product { Name = "Akıllı Bileklik", Category = "Elektronik", Price = 1049.99m, Stock = 44 },
            //    new Product { Name = "Aksiyon Kamerası 4K", Category = "Elektronik", Price = 5420.00m, Stock = 9 },
            //    new Product { Name = "Tripod Telefon Tutucu", Category = "Elektronik", Price = 299.00m, Stock = 72 },
            //    new Product { Name = "100W GaN Hızlı Şarj Cihazı", Category = "Elektronik", Price = 1190.00m, Stock = 26 },
            //    new Product { Name = "Dijital Mutfak Terazisi", Category = "Ev & Yaşam", Price = 415.60m, Stock = 49 },
            //    new Product { Name = "Robot Süpürge", Category = "Ev & Yaşam", Price = 11450.00m, Stock = 50 },
            //    new Product { Name = "Hava Temizleyici Filtre", Category = "Ev & Yaşam", Price = 2180.00m, Stock = 16 },
            //    new Product { Name = "Aromaterapi Difüzörü", Category = "Ev & Yaşam", Price = 675.00m, Stock = 34 },
            //    new Product { Name = "Elektrikli Diş Fırçası", Category = "Ev & Yaşam", Price = 1560.00m, Stock = 21 },
            //    new Product { Name = "Saç Kurutma Makinesi", Category = "Ev & Yaşam", Price = 1790.00m, Stock = 13 },
            //    new Product { Name = "Organik El Kremi", Category = "Ev & Yaşam", Price = 210.00m, Stock = 85 },
            //    new Product { Name = "Yazılım Mimarisi Kitabı", Category = "Hobi & Ofis", Price = 460.00m, Stock = 40 },
            //    new Product { Name = "Noktalı Defter A5", Category = "Hobi & Ofis", Price = 185.00m, Stock = 94 },
            //    new Product { Name = "Dolma Kalem Seti", Category = "Hobi & Ofis", Price = 790.00m, Stock = 20 },
            //    new Product { Name = "Masaüstü Takvim", Category = "Hobi & Ofis", Price = 145.00m, Stock = 110 },
            //    new Product { Name = "Ahşap Satranç Takımı", Category = "Hobi & Ofis", Price = 1150.00m, Stock = 10 },
            //    new Product { Name = "1000 Parça Puzzle", Category = "Hobi & Ofis", Price = 390.00m, Stock = 28 },
            //    new Product { Name = "Akustik Gitar", Category = "Hobi & Ofis", Price = 4350.00m, Stock = 4 },
            //    new Product { Name = "Dijital Piyano Pedalı", Category = "Elektronik", Price = 680.00m, Stock = 25 },
            //    new Product { Name = "Otomatik Kedi Maması Kabı", Category = "Ev & Yaşam", Price = 2290.00m, Stock = 15 },
            //    new Product { Name = "Kedi Tırmalama Kulesi", Category = "Ev & Yaşam", Price = 1420.00m, Stock = 9 },
            //    new Product { Name = "Köpek Gezdirme Tasması", Category = "Ev & Yaşam", Price = 320.00m, Stock = 57 },
            //    new Product { Name = "Akıllı Sulama Sensörü", Category = "Ev & Yaşam", Price = 615.00m, Stock = 33 },
            //    new Product { Name = "Seramik Saksı Seti", Category = "Ev & Yaşam", Price = 440.00m, Stock = 46 },
            //    new Product { Name = "Araç İçi Hava Kompresörü", Category = "Spor & Outdoor", Price = 1275.00m, Stock = 24 },
            //    new Product { Name = "Bagaj Düzenleyici File", Category = "Spor & Outdoor", Price = 265.00m, Stock = 68 },
            //    new Product { Name = "Dijital Multimetre", Category = "Elektronik", Price = 940.00m, Stock = 18 },
            //    new Product { Name = "Hassas Tornavida Seti", Category = "Hırdavat", Price = 510.00m, Stock = 39 }
            //};


            //var azalan = products.Where(p => p.Stock < 10).OrderBy(p => p.Price).Select(p => p).ToList();

            //var satilmayanlar= products.Where(p => p.Stock >50).Max(x=>x.Price);
            //Console.WriteLine(string.Join("\n",azalan));
            //Console.WriteLine("=======================================");
            //Console.WriteLine(string.Join("\n", satilmayanlar));
            //var count = products.Select(x=>x).MaxBy(x=>x.Stock);
            //Console.WriteLine(string.Join("\n", count));


            //var prod=products.Where(p=>p.Price>1000).OrderByDescending(p=>p.Price).ToList();
            //Console.WriteLine(string.Join("\n", prod));
            ////Console.WriteLine("============================");
            ////Console.WriteLine(string.Join("\n", prod.Take(5)));
            ////Console.WriteLine("============================");
            ////Console.WriteLine(string.Join("\n", prod.Skip(5)));
            ////Console.WriteLine("============================");
            ////Console.WriteLine(string.Join("\n", prod.TakeLast(5)));
            ////Console.WriteLine("============================");
            ////Console.WriteLine(string.Join("\n", prod.SkipLast(5)));
            //Console.WriteLine("============================");
            ////Console.WriteLine(string.Join("\n", prod.TakeWhile(p=>p.Stock>20)));
            //Console.WriteLine("============================");
            //Console.WriteLine(string.Join("\n", prod.SkipWhile(p=>p.Stock<30)));
            // Console.WriteLine(string.Join("\n", products));

            // var kategoriler=products.DistinctBy(p=>p.Category).Select(p=>p.Category).ToList();

            // Console.WriteLine(string.Join("\n", kategoriler));

            // Console.WriteLine("============================");
            // var category = products.GroupBy(p => p.Category).Select(p=>p).ToList();
            //// Console.WriteLine(string.Join("\n", category));

            // foreach(var grup in category)
            // {
            //     Console.WriteLine($"{grup.Key}");
            //     Console.WriteLine("============================");
            //     foreach(var product in grup)
            //     {
            //         Console.WriteLine($"     - {product}");
            //     }
            // }


            //var category = products.GroupBy(p => p.Category).Select(p => new
            //{
            //    CategoriAdi = p.Key,
            //    UrunSayisi = p.Count(),
            //    Ortalamafiyat = p.Average(x => x.Price),
            //    StokSayisi = p.Sum(x => x.Stock)
            //}).OrderBy(p=>p.Ortalamafiyat);

            //foreach (var item in category)
            //{
            //    Console.WriteLine($"Kategori Adı: {item.CategoriAdi}, Ürün Sayısı: {item.UrunSayisi}, Ortalama Fiyat: {item.Ortalamafiyat:C2}, Stok Sayısı: {item.StokSayisi}");
            //}

            // anonymus type select
            //var urun = products.Where(p => p.Price > 1000).Select(p => new { ad=p.Name,fiyat=p.Price, kategori=p.Category}).ToList();

            //foreach(var item in urun)
            //{
            //    Console.WriteLine($"{item.ad} - {item.fiyat} {item.kategori}");
            //}

            // indexli select
            //var urun = products.Where(p => p.Price > 1000).Select((p,i)=>$"{i+1}. {p.Name}").ToList();
            //var urun = products.Where(p => p.Price > 1000).OrderByDescending(p=>p.Price).Select((p, i) => new { id = i + 1, ad = p.Name, fiyat = p.Price, kategori = p.Category }).ToList();
            //foreach (var item in urun)
            //{
            //    Console.WriteLine($"{item.id} - {item.kategori} - {item.ad} - {item.fiyat}");
            //}

            //var kategoriler = products.Select(p => p.Category);
            ////Console.WriteLine(string.Join("\n",kategoriler));
            //var kategoriler2 = products.SelectMany(p => p.Category);
            ////Console.WriteLine(string.Join("\n", kategoriler2));

            //int[][] numbers =
            //{
            //    new[] { 1, 2, 3,},
            //    new[] {4,5},
            //    new[] {6,7,8}
            //};

            //int[] numbers2 = { 1, 2, 3, 4, 5, 6, 7, 8 };
            //var nums=numbers.Select(n => n.ToString());
            //Console.WriteLine(nums.Count());
            //var nums2 = numbers.SelectMany(n => n);
            //Console.WriteLine( nums2.Count());

            //var nums3= numbers.SelectMany(n => n);
            //Console.WriteLine(nums3.Count());


            // var urunler = products.Where(p => p.Price > 1000).OrderBy(p => p.Category).ThenBy(p => p.Price).ThenBy(p=>p.Stock).Select(p => p).ToList();
            //// Console.WriteLine(string.Join("\n", urunler));

            // foreach(var u in urunler)
            //     Console.WriteLine($"{u.Category} {u.Price} {u.Stock}");
            // First() varsa getirir yoksa hata fırlatır
            // FirstOrDefault() varsa getirir yoksa tipin varsayılan değerini getirir
            // var urun = products.Where(p=>p.Price>50000).FirstOrDefault();
            // Single() varsa getirir yoksa hata fırlatır
            // SingleOrDefault() varsa getirir yoksa tipin varsayılan değerini getirir
            // Last() varsa getirir yoksa hata fırlatır
            // LastOrDefault() varsa getirir yoksa tipin varsayılan değerini getirir
            //var urun = products.Where(p => p.Price > 50000).LastOrDefault();

            //if (urun != null)
            //    Console.WriteLine(urun);
            //else Console.WriteLine("Bulamadım");

            // var urunler=products.Where(p=>p.Stock>50).ToList();
            // Console.WriteLine(urunler.Count);
            //// Console.WriteLine(urunler.ElementAt(9));

            // Console.WriteLine(urunler.Any(p=>p.Price>1000));
            // Console.WriteLine(urunler.Where(p=>p.Price>1000).Count()>0);
            // Console.WriteLine(urunler.All(p=>p.Price>10));

            var innerJoin = FakeData.Customers.Join(
                FakeData.Orders,
                c=>c.Id,
                o=>o.CustomerId,
                (c, o) => new
                {
                    siparisId=o.Id,
                    musteri=c.Name,
                    adres=c.City,
                    urun=o.ProductName,
                    fiyat=o.Amount
                }
                );
            foreach (var i in innerJoin)
            {
                Console.WriteLine($"{i.siparisId} - {i.musteri} {i.adres} {i.urun} {i.fiyat}");
            }

            Console.WriteLine("=========================================");

            var leftJoin = FakeData.Customers.GroupJoin(
                FakeData.Orders,
                c => c.Id,
                o => o.CustomerId,
                (c, co) =>
               new { c, co })
                .SelectMany(
                x => x.co.DefaultIfEmpty(),
                (x, o) => new
                {
                    Musteri = x.c.Name,
                    adres=x.c.City,
                    urun=o?.ProductName??"Sipariş yok",
                    fiyat=o?.Amount ?? 0m
                }
                );

            foreach (var i in leftJoin)
            {
                Console.WriteLine($"{i.Musteri} - {i.adres}  {i.urun} {i.fiyat}");
            }

            
        }
    }
}
