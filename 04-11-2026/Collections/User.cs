using System;
using System.Collections.Generic;
using System.Text;

namespace Collections
{
    internal class User
    {
        public string TcKimlikNo { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string AdSoyad { get; set; }
        public static Dictionary<string, User> users=new Dictionary<string, User>();
        public User(string tcKimlikNo, string userName, string password, string adSoyad)
        {
            TcKimlikNo = tcKimlikNo;
            UserName = userName;
            Password = password;
            AdSoyad = adSoyad;
            users.Add(tcKimlikNo, this);
        }
        override public string ToString()
        {
            return $"TcKimlikNo: {TcKimlikNo}, UserName: {UserName}, AdSoyad: {AdSoyad}";
        }
    }
}
