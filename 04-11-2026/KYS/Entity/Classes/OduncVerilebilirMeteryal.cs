using KYS.Entity.Interfaces;
using KYS.Exceptions;


namespace KYS.Entity.Classes
{
    internal abstract class OduncVerilebilirMeteryal : Materyal, IOduncAlinabilir
    { 
        public  int? OduncAlanUyeId { get; private set; }
        public  DateTime? OduncAlinmaTarihi { get; private set; }
        public  DateTime? SonIadeTarihi=> OduncAlinmaTarihi?.AddDays(OduncSuresiGunu);
        public bool OduncteMi => OduncAlanUyeId.HasValue;
        public  int OduncSuresiGunu { get; }  
        protected OduncVerilebilirMeteryal(int uyeId,string baslik, int yayinYili) : base(baslik, yayinYili)
        {
            if(OduncteMi)
            {
                throw new MateryalOduncVerilemezException("Materyal ödünç verilemez çünkü zaten ödünç alınmış.");
            }
            OduncAlanUyeId=uyeId;
            OduncAlinmaTarihi = DateTime.Now;
            OduncSuresiGunu = OduncSuresiGun();

        }
        public  void IadeAl()
        {
            OduncAlanUyeId = null;
            OduncAlinmaTarihi = null;
        }
        public abstract decimal OduncGecikmeBedeliHesapla(int gecikmeGunu);
        public abstract void OduncVer(int uyeId, DateTime oduncAlinmaTarihi);

        public override string ToString()
        {
            string oduncDurumu = OduncteMi ? "Evet" : "Hayır";
            string devamMetni = OduncteMi ? $", Son İade Tarihi: {SonIadeTarihi}, Ödünç Alan Üye: {OduncAlanUyeId}" : "";
            return base.ToString()+$": Ödünçtemi: {oduncDurumu},{devamMetni}";
        }

        public abstract int OduncSuresiGun(); 
    }
}
