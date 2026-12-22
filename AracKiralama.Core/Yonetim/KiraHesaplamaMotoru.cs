using AracKiralama.Core.Arayuzler;
using AracKiralama.Core.Modeller;
using AracKiralama.Core.Paketler;

namespace AracKiralama.Core.Yonetim
{
    // Müşteri, araç, paket ve kasko nesnelerinin kendi hesaplarını birleştirir.
    // Hangi türle çalıştığını kontrol etmez, override edilen metotlar çalışır.
    public class KiraHesaplamaMotoru
    {
        public FiyatDetayi Hesapla(Musteri musteri, Arac arac, KiralamaPaketi paket, KaskoPaketi kasko,
            int gun, int km, int gecikmeGunu, decimal hasarTutari)
        {
            if (musteri == null || arac == null || paket == null || kasko == null)
                throw new ArgumentException("Müşteri, araç, paket ve kasko seçilmelidir.");
            if (gun < 1 || gun > Kiralama.EnFazlaGun)
                throw new ArgumentException("Gün sayısı 1 ile " + Kiralama.EnFazlaGun + " arasında olmalıdır.");
            if (km < 0)
                throw new ArgumentException("Kilometre negatif olamaz.");
            if (gecikmeGunu < 0)
                throw new ArgumentException("Gecikme günü negatif olamaz.");
            if (hasarTutari < 0)
                throw new ArgumentException("Hasar tutarı negatif olamaz.");

            decimal kiraBedeli = paket.KiraBedeliUygula(arac.KiraBedeliHesapla(gun));

            // Kampanya her araçta yok, bu yüzden arayüzü uygulayıp uygulamadığına bakılıyor.
            decimal kampanyaIndirimi = 0;
            if (arac is IKampanyalanabilir kampanyali)
                kampanyaIndirimi = kampanyali.KampanyaIndirimiHesapla(gun, kiraBedeli);

            decimal musteriIndirimi = musteri.IndirimHesapla(kiraBedeli - kampanyaIndirimi);
            decimal kmAsimBedeli = arac.KmAsimBedeliHesapla(km, paket.KmLimitiHesapla(arac, gun));
            decimal kaskoBedeli = kasko.PrimHesapla(arac, gun);
            decimal gecikmeBedeli = arac.GecikmeBedeliHesapla(gecikmeGunu);
            decimal hasarBedeli = kasko.HasarPayiHesapla(hasarTutari);

            return new FiyatDetayi(kiraBedeli, kampanyaIndirimi, musteriIndirimi, kmAsimBedeli,
                kaskoBedeli, gecikmeBedeli, hasarBedeli);
        }

        public string KampanyaBilgisi(Arac arac)
        {
            if (arac is IKampanyalanabilir kampanyali)
                return kampanyali.KampanyaAciklamasi;
            return "Bu araç için kampanya yok.";
        }
    }
}
