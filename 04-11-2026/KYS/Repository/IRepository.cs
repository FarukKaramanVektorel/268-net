using KYS.Entity.Interfaces;

namespace KYS.Repository
{
    internal interface IRepository<T> where T: IEntity
    {
        int Sayi { get; }
        void Ekle(T kayit);
    }
}
