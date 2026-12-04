using KYS.Entity.Interfaces;
using System.Collections.Generic;

namespace KYS.Repository
{
    internal class Repository<T>  where T : IEntity
    {
        private readonly Dictionary<int, T> _kayitlar = new();
        private readonly string _kayitAdi;

        public Repository(string? kayitAdi = null)
        {
            _kayitAdi = kayitAdi ?? typeof(T).Name;
        }

        public int Sayi => _kayitlar.Count;

        public void Ekle(T kayit)
        {
            if (_kayitlar.ContainsKey(kayit.Id))
            {
                throw new Exceptions.TekrarEdenKayitException($"{_kayitAdi} (ID: {kayit.Id})");
            }

            _kayitlar.Add(kayit.Id, kayit);
        }

        public T Getir(int id)
        {
            if (!_kayitlar.TryGetValue(id, out T kayit))
            {
                throw new Exceptions.KayitBulunamadiException(id, _kayitAdi);
            }
            return kayit;
        }

        public bool Sil(int id)
        {
            return _kayitlar.Remove(id);
        }

        public List<T> GetirTumKayitlar()
        {
            return _kayitlar.Values.ToList();
        }

        public List<T> Bul(Predicate<T> predicate)
        {
            var sonuc=new List<T>();
            foreach (var kayit in _kayitlar.Values)
            {
                if (predicate(kayit))
                {
                    sonuc.Add(kayit);
                }
            }
            return sonuc;
        }
           


    }
}
