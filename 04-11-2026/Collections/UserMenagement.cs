using System;
using System.Collections.Generic;
using System.Text;

namespace Collections
{
    internal class UserMenagement
    {
        public static void Start()
        {
            LoadData();
            StartMenu();
        }

        private static void StartMenu()
        {
            while(true)
            {
                int choice = Util.IntAl("1- Giriş Yap\n2- Çıkış\nSeçiminiz: ");
                if (choice == 1)
                {
                    string tcKimlikNo = Util.TextAl("Tc Kimlik No: ");
                    if (User.users.TryGetValue(tcKimlikNo, out User user))
                    {
                        string password = Util.TextAl("Şifre: ");
                        if (user.Password == password)
                        {
                            Console.WriteLine("Giriş Başarılı");
                            Console.WriteLine($"Hoş geldiniz : {user}");
                        }
                        else
                        {
                            Console.WriteLine("Şifre Hatalı");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Kullanıcı Bulunamadı");
                    }
                }
                else if (choice == 2)
                {
                    Console.WriteLine("BYE BYE HAPPYNESS");
                    return;
                }
            }
        }

        private static void LoadData()
        {
            User user = new User("10000000146", "ahmet.yilmaz", "P@ssw0rd1!", "Ahmet Yılmaz");
            User user2 = new User("10000000252", "ayse.kaya", "Sifre#2026a", "Ayşe Kaya");
            User user3 = new User("10000000368", "mehmet.demir", "Dmr!7890x", "Mehmet Demir");
            User user4 = new User("10000000474", "zeynep.celik", "Zynp$4321", "Zeynep Çelik");
            User user5 = new User("10000000580", "emre.sahin", "Shn*9988m", "Emre Şahin");
            User user6 = new User("10000000696", "elif.yildiz", "El!f2026k", "Elif Yıldız");
            User user7 = new User("10000000702", "can.ozdemir", "C@nOzdmr1", "Can Özdemir");
            User user8 = new User("10000000818", "selin.arslan", "Arsln#5544", "Selin Arslan");
            User user9 = new User("10000000924", "burak.koc", "K0c!1122b", "Burak Koç");
            User user10 = new User("10000001030", "merve.aydin", "Aydn$7766", "Merve Aydın");
        }
    }
}
