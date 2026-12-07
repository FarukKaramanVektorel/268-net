using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Repository
{
    public class Islem
    {
        private readonly Action _geriAleylemi;
        public string Aciklama { get; }
        public DateTime Zaman { get; }
        public Islem(string aciklama, Action geriAleylemi)
        {
            Aciklama = aciklama;
            Zaman = DateTime.Now;
            _geriAleylemi = geriAleylemi;
        }

        public void GeriAl()
        {
            _geriAleylemi();
        }
        public override string ToString()
        {
            return $"{Zaman:dd.MM.yyyy HH:mm:ss} - {Aciklama}";
        }

    }
}
