using System;
using System.Collections.Generic;
using System.Text;

namespace KYS.Entity.Interfaces
{
    internal interface IOduncAlinabilir
    {        
        int? OduncAlanUyeId { get;  }
        DateTime? OduncAlinmaTarihi { get; }
        DateTime? SonIadeTarihi { get; }
        bool OduncteMi { get; }
        int OduncSuresiGunu { get; }


        int OduncSuresiGun();
        void OduncVer(int uyeId, DateTime oduncAlinmaTarihi);
        void IadeAl();
        decimal OduncGecikmeBedeliHesapla(int gecikmeGunu);
    }
}
