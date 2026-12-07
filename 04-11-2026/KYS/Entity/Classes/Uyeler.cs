using KYS.Entity.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Entity.Classes
{
    public class Uyeler : IEntity
    {
        private static int _sonId = 1000;

        public int Id { get; private set; }
        private string _adSoyad;

        private List<int> _oduncAlinanMateryaller = new List<int>();

        public List<int> OduncAlinanMateryaller => new List<int>(_oduncAlinanMateryaller);
        public string AdSoyad
        {
            get { return _adSoyad; }
            set { _adSoyad = value; }
        }
        private string _email;       

        public string Email {
            get => _email;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Email boş olamaz.");
                }
                _email = value.Trim();
            }
        }

        public decimal Borc { get; private set; } = 0;
        public virtual int MaksimumOduncSayisi => 5;
        public virtual string UyelikTuru => "Ogrenci";

        public Uyeler(string adSoyad, string email)
        {
            _adSoyad = adSoyad;
            _email = email;
            Id = ++_sonId;
        }
        public void OduncEkle(int materyalId)
        {
            _oduncAlinanMateryaller.Add(materyalId);
        }
        public void OduncCikar(int materyalId)
        {
            _oduncAlinanMateryaller.Remove(materyalId);
        }
        public void BorcEkle(decimal miktar)
        {
            if (miktar < 0)
            {
                throw new ArgumentException("Borc miktarı negatif olamaz.");
            }
            Borc += miktar;
        }

        public void BorcOde(decimal miktar)
        {
            if (miktar < 0)
            {
                throw new ArgumentException("Ödenecek miktar negatif olamaz.");
            }
            if (miktar > Borc)
            {
                throw new ArgumentException("Ödenecek miktar borçtan fazla olamaz.");
            }
            Borc -= miktar;
        }

        public override string ToString()
        {
            return $"Uyeler:{Id}, Ad Soyad: {AdSoyad}, Email: {Email}, Borç: {Borc}";
        }

    }
}
