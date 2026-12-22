using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    public class KurumsalMusteriOlusturucu : MusteriOlusturucu
    {
        public override string TurAdi { get { return "Kurumsal"; } }
        public override string KimlikEtiketi { get { return "Vergi No:"; } }
        public override int KimlikUzunlugu { get { return 10; } }
        public override string AdEtiketi { get { return "Yetkili kişi:"; } }
        public override bool EkAlanVarMi { get { return true; } }

        public override Musteri Olustur(string kimlikNo, string adSoyad, string telefon, DateTime ehliyetTarihi, string firmaAdi)
        {
            return new KurumsalMusteri(kimlikNo, firmaAdi, adSoyad, telefon, ehliyetTarihi);
        }
    }
}
