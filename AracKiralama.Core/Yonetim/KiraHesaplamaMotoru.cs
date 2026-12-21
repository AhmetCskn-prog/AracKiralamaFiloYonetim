using AracKiralama.Core.Arayuzler;
using AracKiralama.Core.Modeller;
using AracKiralama.Core.Paketler;

namespace AracKiralama.Core.Yonetim
{
    // Araç, paket ve kasko nesnelerinin kendi hesaplarını birleştirir.
    // Araç türünün ne olduğunu kontrol etmez, override edilen metotlar çalışır.
    public class KiraHesaplamaMotoru
    {
        public FiyatDetayi Hesapla(Arac arac, KiralamaPaketi paket, KaskoPaketi kasko, int gun, int km, int gecikmeGunu)
        {
            if (arac == null || paket == null || kasko == null)
                throw new ArgumentException("Araç, paket ve kasko seçilmelidir.");
            if (gun < 1 || gun > Kiralama.EnFazlaGun)
                throw new ArgumentException("Gün sayısı 1 ile " + Kiralama.EnFazlaGun + " arasında olmalıdır.");
            if (km < 0)
                throw new ArgumentException("Kilometre negatif olamaz.");
            if (gecikmeGunu < 0)
                throw new ArgumentException("Gecikme günü negatif olamaz.");

            decimal kiraBedeli = paket.KiraBedeliUygula(arac.KiraBedeliHesapla(gun));
            decimal kmAsimBedeli = arac.KmAsimBedeliHesapla(km, paket.KmLimitiHesapla(arac, gun));
            decimal kaskoBedeli = kasko.PrimHesapla(arac, gun);
            decimal gecikmeBedeli = arac.GecikmeBedeliHesapla(gecikmeGunu);

            // Kampanya her araçta yok, bu yüzden arayüzü uygulayıp uygulamadığına bakılıyor.
            decimal indirim = 0;
            if (arac is IKampanyalanabilir kampanyali)
                indirim = kampanyali.KampanyaIndirimiHesapla(gun, kiraBedeli);

            return new FiyatDetayi(kiraBedeli, indirim, kmAsimBedeli, kaskoBedeli, gecikmeBedeli);
        }

        public string KampanyaBilgisi(Arac arac)
        {
            if (arac is IKampanyalanabilir kampanyali)
                return kampanyali.KampanyaAciklamasi;
            return "Bu araç için kampanya yok.";
        }
    }
}
