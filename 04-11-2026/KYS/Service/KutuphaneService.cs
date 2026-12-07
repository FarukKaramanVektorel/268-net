using KYS.Entity.Classes;
using KYS.Entity.Interfaces;
using KYS.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Service
{
    public class KutuphaneService
    {

        private readonly Repository<Uyeler> _uyeRepository = new("Üye");
        private readonly Repository<Materyal> _materyaller = new("Materyal");
        private readonly HashSet<string> _isbnler = new();
        private readonly Dictionary<int, Queue<Uyeler>> _rezervasyonlar = new();
        private readonly Stack<Islem> _islemGecmisi = new();

        public int GeriAlinabilirİslemSayisi()
        {           
            return _islemGecmisi.Count;
        }

        public void MateryalEkle(Materyal materyal)
        {
            if (materyal is Kitap kitap && !_isbnler.Add(kitap.IsbnNo))
            {
                throw new Exceptions.TekrarEdenKayitException($"Kitap (ISBN: {kitap.IsbnNo})");
            }
            _materyaller.Ekle(materyal);
            IslemKaydet($"Materyal Eklendi: {materyal.Baslik}", () =>
            {
                if (materyal is OduncVerilebilirMeteryal o && o.OduncteMi)
                {
                    throw new Exceptions.OduncVerilemezException(materyal);
                }
                _materyaller.Sil(materyal.Id);

                if (materyal is Kitap k)
                {
                    _isbnler.Remove(k.IsbnNo);
                }
                _rezervasyonlar.Remove(materyal.Id);
            });
        }
        public void UyeEkle(Uyeler uye)
        {
            _uyeRepository.Ekle(uye);
            IslemKaydet($"Üye Eklendi: {uye.AdSoyad}", () =>
            {
                if (uye.OduncAlinanMateryaller.Count > 0)
                {
                    throw new Exceptions.MaksimumOduncException(uye);
                }
                _uyeRepository.Sil(uye.Id);
            });
        }

        public DateTime OduncVer(int materyalId, int uyeId)
        {
            Materyal materyal = _materyaller.Getir(materyalId);
            Uyeler uye = _uyeRepository.Getir(uyeId);
            if(materyal is not IOduncAlinabilir odunc)
            {
                throw new Exceptions.OduncVerilemezException(materyal);
            }
            if(odunc.OduncteMi)
            {
                throw new Exceptions.OduncVerilemezException(materyal);
            }
            if (uye.Borc>0)
            {
                throw new Exceptions.BorcluUyeException(uye);
            }

            if (uye.OduncAlinanMateryaller.Count >= uye.MaksimumOduncSayisi)
            {
                throw new Exceptions.MaksimumOduncException(uye);
            }

            bool siradanGeldi = false;

            if (_rezervasyonlar.TryGetValue(materyalId, out Queue<Uyeler>? sira)&&sira.Count>0)
            {
                Uyeler siradakiUye = sira.Peek();
                if(siradakiUye.Id != uyeId)
                {
                    throw new Exceptions.RezervasyonException($"Bu materyal için rezervasyon var ama siz değil: {siradakiUye.AdSoyad}");
                }
                else
                {
                    sira.Dequeue();
                    siradanGeldi = true;
                }
            }
            odunc.OduncVer(uyeId,DateTime.Now);
            uye.OduncEkle(materyalId);

            IslemKaydet($"Ödünç Verildi: {materyal.Baslik} - {uye.AdSoyad}", () =>
            {
                odunc.IadeAl();
                uye.OduncCikar(materyalId);
                if (siradanGeldi)
                {
                   SiraninBasinaEkle(materyalId, uye);
                }
            });

            return DateTime.Today.AddDays(odunc.OduncSuresiGunu);
        }

        public (int GecikmeGunu,decimal Ucret,Uyeler? siradaki) IadeAl(int materyalId, DateTime iadeTarihi)
        {
            Materyal materyal = _materyaller.Getir(materyalId);
            if(materyal is not IOduncAlinabilir odunc)
            {
                throw new Exceptions.OduncVerilemezException(materyal);
            }
            DateTime? oduncAlinmaTarihi = odunc.OduncAlinmaTarihi;
            int uyeId = odunc.OduncAlanUyeId ?? throw new Exceptions.KayitBulunamadiException(-1, "Üye");
            if(iadeTarihi < oduncAlinmaTarihi)
            {
                throw new ArgumentException("İade tarihi ödünç alma tarihinden önce olamaz.");
            }
            Uyeler uye = _uyeRepository.Getir(uyeId);
            DateTime sonIadeTarihi = oduncAlinmaTarihi.Value.AddDays(odunc.OduncSuresiGunu);
            int gecikmeGunu = (iadeTarihi - sonIadeTarihi).Days;
            decimal ucret = odunc.OduncGecikmeBedeliHesapla(gecikmeGunu);

            if(ucret>0)
            {
                uye.BorcEkle(ucret);
            }
            IslemKaydet($"İade Alındı: {materyal.Baslik} - {uye.AdSoyad} - Gecikme: {gecikmeGunu} gün - Ücret: {ucret:C}", () =>
            {
                odunc.OduncVer(uyeId, oduncAlinmaTarihi.Value);
                uye.OduncEkle(materyalId);
                if(ucret>0) uye.BorcOde(ucret);
                
            });
            Uyeler? siradakiUye = null;
            if(_rezervasyonlar.TryGetValue(materyalId, out Queue<Uyeler>? sira) && sira.Count > 0)
            {
                siradakiUye = sira.Peek();
            }
            return (gecikmeGunu, ucret, siradakiUye);
        }

        public int RezervasyonYap(int materyalId, int uyeId)
        {
            Materyal materyal = _materyaller.Getir(materyalId);
            Uyeler uye = _uyeRepository.Getir(uyeId);

            if(materyal is not IOduncAlinabilir odunc)
            {
                throw new Exceptions.OduncVerilemezException(materyal);
            }

            if(odunc.OduncteMi)
            {
                throw new Exceptions.RezervasyonException("Materyal ödünçte, rezervasyon yapılamaz.");
            }

            if(odunc.OduncAlanUyeId == uyeId)
            {
                throw new Exceptions.RezervasyonException("Materyal zaten sizin tarafınızdan ödünç alınmış.");
            }
            if(!_rezervasyonlar.TryGetValue(materyalId, out Queue<Uyeler>? sira))
            {
                sira = new Queue<Uyeler>();
                _rezervasyonlar[materyalId] = sira;
            }
            if(sira.Contains(uye))
            {
                throw new Exceptions.RezervasyonException("Materyal için zaten sıradasınız.");
            }

            sira.Enqueue(uye);
            IslemKaydet($"Rezervasyon Yapıldı: {materyal.Baslik} - {uye.AdSoyad}", () =>
            {
                Siradancikar(materyalId, uye);
            });

            return sira.Count;
        }



        public void IslemKaydet(string islem, Action action)
        {
            _islemGecmisi.Push(new Islem(islem, action));
        }

        public void Siradancikar(int materyalId,Uyeler uye)
        {
            var yeniSira = new Queue<Uyeler>();
            foreach (var u in _rezervasyonlar[materyalId])
            {
                if (u.Id != uye.Id)
                {
                    yeniSira.Enqueue(u);
                }
            }
            _rezervasyonlar[materyalId] = yeniSira;
        }

        public void SiraninBasinaEkle(int materyalId, Uyeler uye)
        {
           
            var yeniSira = new Queue<Uyeler>();
            yeniSira.Enqueue(uye);

            if(_rezervasyonlar.TryGetValue(materyalId, out Queue<Uyeler>? eskiSira))
            {
                foreach (var u in eskiSira)
                {
                    yeniSira.Enqueue(u);
                }
            }
           
            _rezervasyonlar[materyalId] = yeniSira;
        }


        public void BorcOde(int uyeId, decimal miktar)
        {

            Uyeler uye = _uyeRepository.Getir(uyeId);
            uye.BorcOde(miktar);

           
            IslemKaydet($"Borc Ödendi: {uye.AdSoyad} - Miktar: {miktar:C}", () =>
            {
                uye.BorcEkle(miktar);
            });
        }

        public string SonIslemiGeriAl()
        {
            if (_islemGecmisi.Count == 0)
            {
                throw new InvalidOperationException("Geri alınacak işlem yok.");
            }
            Islem sonIslem = _islemGecmisi.Pop();
            sonIslem.GeriAl();
            return sonIslem.ToString();
        }

        public void GecmisIslemleriTemizle()
        {
            _islemGecmisi.Clear();
        }
        public List<Materyal> TumMateryaller()
        {
            return _materyaller.GetirTumKayitlar();
        }

        public List<Uyeler> TumUyeler()
        {
            return _uyeRepository.GetirTumKayitlar();
        }

        public List<Materyal> MateryalBul(string kelime)
        {
            return _materyaller.Bul(m => m.Baslik.Contains(kelime) || (m is Kitap kitap && kitap.Yazar.Contains(kelime)));
        }

        public List<Uyeler> UyeBul(Predicate<Uyeler> predicate)
        {
            return _uyeRepository.Bul(predicate);
        }
        public List<Materyal> GecikmisMateryalBul(DateTime tarih) => _materyaller.Bul(m => m is IOduncAlinabilir odunc && odunc.OduncteMi && odunc.OduncAlinmaTarihi.HasValue && tarih > odunc.OduncAlinmaTarihi.Value.AddDays(odunc.OduncSuresiGunu));

        public List<Uyeler> BorcluUyelerBul() => _uyeRepository.Bul(u => u.Borc > 0);

        public Dictionary<string,int> MateryalSayilari() => _materyaller.GetirTumKayitlar().GroupBy(m => m.MateryalTuru).ToDictionary(g => g.Key, g => g.Count());

        public List<string> RezervasyonOzeti()
        {
            var ozet = new List<string>();
            foreach (var kvp in _rezervasyonlar)
            {
                int materyalId = kvp.Key;
                Queue<Uyeler> sira = kvp.Value;
                Materyal materyal = _materyaller.Getir(materyalId);
                string siradakiUyeAdSoyad = sira.Count > 0 ? sira.Peek().AdSoyad : "Yok";
                ozet.Add($"Materyal: {materyal.Baslik} - Siradaki Üye: {siradakiUyeAdSoyad}");
            }
            return ozet;
        }


        public List<Islem> IslemGecmisi() => _islemGecmisi.ToList();


    }
}
