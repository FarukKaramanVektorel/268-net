using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Entity.Classes
{
    internal class DVD : OduncVerilebilirMeteryal
    {

        private int _sure;
        public int Sure
        {
            get { return _sure; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Süre sıfırdan büyük olmalıdır.");
                }
                _sure = value;
            }
        }

        public DVD(int sure, int uyeId, string baslik, int yayinYili) : base(uyeId, baslik, yayinYili)
        {
            _sure = sure;
        }

        public override string MateryalTuru => "DVD";

        public override decimal OduncGecikmeBedeliHesapla(int gecikmeGunu)
        {
            if(gecikmeGunu <= 2)
            {
                return 0;
            }
            return (gecikmeGunu - 2) * 150; 
        }

        public override void OduncVer(int uyeId, DateTime oduncAlinmaTarihi)
        {
            
        }

        protected override string DetayBilgisi()
        {
            return $", Süre: {Sure} dakika";
        }

        public override int OduncSuresiGun()
        {
            return 7;
        }
    }
}
