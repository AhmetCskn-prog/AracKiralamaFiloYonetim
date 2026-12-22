using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    // Müşteri formunda tür seçimi için. AracOlusturucu ile aynı mantıkta çalışır,
    // form hangi etiketi göstereceğini ve hangi nesneyi oluşturacağını bu sınıftan öğrenir.
    public abstract class MusteriOlusturucu
    {
        public abstract string TurAdi { get; }
        public abstract string KimlikEtiketi { get; }
        public abstract int KimlikUzunlugu { get; }
        public abstract string AdEtiketi { get; }
        public abstract bool EkAlanVarMi { get; }

        public abstract Musteri Olustur(string kimlikNo, string adSoyad, string telefon, DateTime ehliyetTarihi, string firmaAdi);

        public override string ToString()
        {
            return TurAdi;
        }
    }
}
