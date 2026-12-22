using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    public class BireyselMusteriOlusturucu : MusteriOlusturucu
    {
        public override string TurAdi { get { return "Bireysel"; } }
        public override string KimlikEtiketi { get { return "T.C. Kimlik No:"; } }
        public override int KimlikUzunlugu { get { return 11; } }
        public override string AdEtiketi { get { return "Ad soyad:"; } }
        public override bool EkAlanVarMi { get { return false; } }

        // Bireysel müşteride firma adı kullanılmaz.
        public override Musteri Olustur(string kimlikNo, string adSoyad, string telefon, DateTime ehliyetTarihi, string firmaAdi)
        {
            return new BireyselMusteri(kimlikNo, adSoyad, telefon, ehliyetTarihi);
        }
    }
}
