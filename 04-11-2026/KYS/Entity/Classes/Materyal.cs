using KYS.Entity.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Entity.Classes
{
    internal abstract class Materyal:IEntity
    {
        public int Id { get; }
		private static int _sonId;
        private string _baslik = "";
        private int _yayinYili;
        public string Baslik
        {
            get { return _baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                   throw new ArgumentException("Başlık boş olamaz.");
                }
                _baslik = value.Trim();
            }
        }
        public int YayinYili
        {
            get { return _yayinYili; }
            set
            {
                if (value < 1500 || value > DateTime.Now.Year)
                {
                    throw new ArgumentException("Geçersiz yayın yılı.");
                }
                _yayinYili = value;
            }
        }
        public abstract string MateryalTuru { get; }   

        protected Materyal(string baslik, int yayinYili)
        {
            Id = ++_sonId;
            Baslik = baslik;
            YayinYili = yayinYili;
        }
        protected abstract string DetayBilgisi();
        override public string ToString()
        {
            return $"Id: {Id}, Başlık: {Baslik}, Yayın Yılı: {YayinYili}, Tür: {MateryalTuru}, Detay Bilgisi: {DetayBilgisi()}";
        }



    }
}
