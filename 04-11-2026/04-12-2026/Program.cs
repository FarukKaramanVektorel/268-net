namespace _04_12_2026
{
    internal class Program
    {
        delegate void Islem(int sayi);
        delegate void Bildirim(string mesaj);
        delegate int MatematikselIslem(int sayi1, int sayi2);
       
        static void Main(string[] args)
        {
            /*Delegate delegate, bir METODU işaret eden, metodu bir DEĞİŞKEN gibi taşımayı, başka bir metoda PARAMETRE olarak göndermeyi ve daha SONRA çağırmayı sağlayan bir TİPTİR.Normalde bir değişken bir veriyi(int, string vb.) tutar; bir delegate değişkeni ise bir METODUN KENDİSİNİ tutar. */
            //Islem islem = KareYazdir;
            //islem(5);
            //islem = KupYazdir;
            //islem(5);
            //HesaplaVeYazdir(5, 3, Topla);
            //HesaplaVeYazdir(5, 3, Carp);
            //HesaplaVeYazdir(5, 3, Cikar);
            //HesaplaVeYazdir(5, 3, Bol);
            //Bildirim Bildirimsistemi = EPostaGonder;           
            //Bildirimsistemi += SmsGonder;           
            //Bildirimsistemi += LogYazdir;
            //Bildirimsistemi("Merhaba, bu bir test mesajıdır.");

            //--------------------------------------------------
            //Action Kullanımı
            /*
             * Her seferinde kendi delegate TÜRÜMÜZÜ tanımlamak yerine, .NET Framework, en sık 
            ihtiyaç duyulan delegate KALIPLARINI HAZIR olarak sunar. Action<T>, PARAMETRE 
            alan ama DEĞER DÖNDÜRMEYEN (void) metotları temsil eden HAZIR bir generic 
            delegate türüdür. 
             */

            // Action Void, Action<T>, Action<T1,T2>
            //Action selamVer = () => Console.WriteLine("Selam!");
            //selamVer();

            //Action<int> sayiYazdir = (sayi) => Console.WriteLine(sayi);

            //sayiYazdir(10);

            //Action<int, int> sayilariTopla = (sayi1, sayi2) => Console.WriteLine(sayi1 + sayi2);

            //sayilariTopla(5, 7);

            //Action<string> logYazdir = LogYazdir;
            //logYazdir("Bu bir log mesajıdır.");

            // Func Kullanımı
            /*
             * Func<...>, PARAMETRE(ler) alan VE bir DEĞER DÖNDÜREN metotları temsil eden 
hazır generic delegate türüdür. Sözdiziminde EN SON yazılan tip parametresi HER 
ZAMAN dönüş tipini (TResult) temsil eder, öncekiler girdi parametreleridir. 
             */
            //Func<int,int,int> sayilariTopla = (sayi1, sayi2) => sayi1 + sayi2;
            //Console.WriteLine(sayilariTopla(45, 3));


            // Predicate Kullanımı
            /*
             * Predicate<T>, TEK bir T tipinde parametre alan ve HER ZAMAN bool döndüren ÖZEL bir delegate türüdür. Aslında Func<T, bool> ile AYNI işi görür, ancak 'bu değer BİR KOŞULU sağlıyor mu?' türünden SORULAR için daha ANLAMLI (semantik olarak açık) bir isimlendirmedir ve List<T>.Find, FindAll, RemoveAll gibi METOTLARDA sıkça karşımıza çıkar.
             */

            Predicate<int> tekMi = (sayi) => sayi % 2 != 0;
            Console.WriteLine(tekMi(5));
            Console.WriteLine(tekMi(6));

            Predicate<string> uzunMu = (metin) => metin.Length >= 5;
            Console.WriteLine(uzunMu("Merhaba"));
            Console.WriteLine(uzunMu("Selam"));



        }

        public static void KareYazdir(int sayi)
{
Console.WriteLine(sayi * sayi);
}

public static void KupYazdir(int sayi)
{
Console.WriteLine(sayi * sayi * sayi);
}

static int Topla(int sayi1, int sayi2)
{
return sayi1 + sayi2;
}

static void EPostaGonder(string mesaj)
{
Console.WriteLine("E-Posta Gönderildi: " + mesaj);
}
static void SmsGonder(string mesaj)
{
Console.WriteLine("SMS Gönderildi: " + mesaj);
}
static void LogYazdir(string mesaj)
{
Console.WriteLine("Log Yazdırıldı: " + mesaj);
}
static int HesaplaVeYazdir(int sayi1, int sayi2, MatematikselIslem islem)
{
int sonuc = islem(sayi1, sayi2);
Console.WriteLine(sonuc);
return sonuc;
}

static int Carp(int sayi1, int sayi2)
{
return sayi1 * sayi2;
}
static int Cikar(int sayi1, int sayi2)
{
return sayi1 - sayi2;
}
static int Bol(int sayi1, int sayi2)
{
if(sayi2 == 0)
{
    throw new DivideByZeroException("Sayı 0'a bölünemez.");
}
return sayi1 / sayi2;
}


}
}
