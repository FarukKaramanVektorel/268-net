namespace GenericTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Box kutu = new Box();
            //kutu.add(new Defter());
            //kutu.add(new Kitap());
            //kutu.add(new Gofret());
            //kutu.add(new FotografMakinasi());
            //kutu.add(45);
            //kutu.add("Abdullah");
            //kutu.add(10.45);
            //kutu.add('A');
            //foreach(var obj in kutu.esyalar)
            //{
            //    if(obj is Kitap ktp)
            //    {
            //        ktp.oku();
            //    }
            //}

            //Kutu<Defter> box = new Kutu<Defter>();
            //box.add(new Defter());
            //box.add(new Defter());
            //box.add(new Defter());
            //box.add(new Defter());
            //box.add(new Defter());
            //box.add(new Defter());
            //box.add(new Defter());
            //box.add(new Defter());
            //box.add(new Defter());
            //foreach(Defter dft in box.arr)
            //{
            //    Console.WriteLine(dft);
            //}
            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, };
            //Util.print("Bişeyler");
            //Util.print(459);
            //Util.print('a');
            //Util.print(numbers);
            //Util.print(new Defter());
            //Util.print(new Kitap());


            //Bag<string> names = new Bag<string>();
            //names.add("Mehmet");            
            //names.add("Mehtap");
            //names.add("Melek");
            //names.add("Murtaza");
            //names.add("Ahmet");
            //names.add("Ayşe");
            //Console.WriteLine("eleman sayisi: "+names.size());
            //names.list();
            //names.remove("Melek");
            //Console.WriteLine("eleman sayisi: " + names.size());
            //names.list();

            //Bag<Student> ogrenciler = new Bag<Student>();

            //ogrenciler.add(new Student("Ali", 1));
            //ogrenciler.add(new Student("Aliye", 2));
            //ogrenciler.add(new Student("Alaattin", 3));
            //ogrenciler.add(new Student("Gıyaseddin", 4));
            //ogrenciler.add(new Student("Mehmet", 5));

            //(string, double) musteri = ("Ayşe Keskin", 785.99);
            //Console.WriteLine(musteri);

            //(string Ad, double Maas) personel = ("Ahmet Kalaycı", 78456);
            //Console.WriteLine(personel.Ad);
            //var sonuc = Util.Bol(45, 6);
            //Console.WriteLine($"Sonuç: {sonuc.Sonuc}, Kalan: {sonuc.Kalan}");
            //(int sonuc1, int _) = Util.Bol(68, 9);
            //Console.WriteLine(sonuc1);


            string kelime = "ADAM";

            Console.WriteLine(kelime.FirstCharUpper());
            Console.WriteLine(kelime.Palindrom());



            var kisi = new { Ad = "elif", soyad = "bayraktar", Yas = 25 };
            Console.WriteLine(kisi.Ad);
            Console.WriteLine(kisi.soyad);
            Console.WriteLine(kisi.Yas);
            var kisiler =new[]
            {
                new {Ad="a"},
                new {Ad="b"}
            };
            foreach(var k in kisiler)
            {
                Console.WriteLine(k.Ad);
            }
        }
    }
}
