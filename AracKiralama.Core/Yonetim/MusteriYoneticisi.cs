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

        // Ad, firma adı veya kimlik/vergi no içinde arama yapar.
        public List<Musteri> Ara(string metin)
        {
            string aranan = (metin ?? "").Trim();
            return musteriler.Values.Where(m => m.GorunenAd.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || m.KimlikNo.Contains(aranan)).ToList();
        }

        // internal: açık kiralama kontrolü KiralamaSistemi.MusteriSil() içinde yapıldığı için
        // formlar bu metodu doğrudan çağıramaz.
        internal void MusteriSil(Musteri musteri)
        {
            if (musteri == null || !musteriler.ContainsKey(musteri.KimlikNo))
                throw new InvalidOperationException("Müşteri bulunamadı.");
            musteriler.Remove(musteri.KimlikNo);
        }
    }
}
