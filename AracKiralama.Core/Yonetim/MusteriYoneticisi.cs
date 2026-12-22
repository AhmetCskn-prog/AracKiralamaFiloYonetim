using AracKiralama.Core.Modeller;
using AracKiralama.Core.Olusturucular;

namespace AracKiralama.Core.Yonetim
{
    public class MusteriYoneticisi
    {
        // Anahtar: bireyselde T.C. no (11 hane), kurumsalda vergi no (10 hane)
        private readonly Dictionary<string, Musteri> musteriler = new Dictionary<string, Musteri>();

        private readonly List<MusteriOlusturucu> musteriTurleri = new List<MusteriOlusturucu>
        {
            new BireyselMusteriOlusturucu(),
            new KurumsalMusteriOlusturucu()
        };

        public List<MusteriOlusturucu> MusteriTurleri
        {
            get { return new List<MusteriOlusturucu>(musteriTurleri); }
        }

        public void MusteriEkle(Musteri musteri)
        {
            if (musteri == null)
                throw new ArgumentException("Müşteri bilgisi boş olamaz.");
            if (musteriler.ContainsKey(musteri.KimlikNo))
                throw new InvalidOperationException(musteri.KimlikNo + " numarası ile kayıtlı müşteri var.");
            musteriler.Add(musteri.KimlikNo, musteri);
        }

        public List<Musteri> TumMusteriler()
        {
            return musteriler.Values.ToList();
        }
    }
}
