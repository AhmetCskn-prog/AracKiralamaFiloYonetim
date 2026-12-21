using AracKiralama.Core.Modeller;
using AracKiralama.Core.Olusturucular;

namespace AracKiralama.Core.Yonetim
{
    public class FiloYoneticisi
    {
        // Plaka benzersiz olduğu için anahtar olarak kullanılıyor.
        private readonly Dictionary<string, Arac> araclar = new Dictionary<string, Arac>();

        private readonly List<AracOlusturucu> aracTurleri = new List<AracOlusturucu>
        {
            new OtomobilOlusturucu(),
            new KamyonetOlusturucu(),
            new MotosikletOlusturucu(),
            new ElektrikliAracOlusturucu()
        };

        // Dışarıdan listeye ekleme yapılamasın diye kopyası veriliyor.
        public List<AracOlusturucu> AracTurleri
        {
            get { return new List<AracOlusturucu>(aracTurleri); }
        }

        public int ToplamArac
        {
            get { return araclar.Count; }
        }

        public void AracEkle(Arac arac)
        {
            if (arac == null)
                throw new ArgumentException("Araç bilgisi boş olamaz.");
            if (araclar.ContainsKey(arac.Plaka))
                throw new InvalidOperationException(arac.Plaka + " plakalı araç zaten kayıtlı.");
            araclar.Add(arac.Plaka, arac);
        }

        public void AracSil(string plaka)
        {
            Arac arac = AracBul(plaka);
            if (arac.Durum == AracDurumu.Kirada)
                throw new InvalidOperationException("Kirada olan araç silinemez.");
            araclar.Remove(arac.Plaka);
        }

        public Arac AracBul(string plaka)
        {
            string anahtar = Arac.PlakaDuzenle(plaka);
            if (!araclar.ContainsKey(anahtar))
                throw new InvalidOperationException(anahtar + " plakalı araç bulunamadı.");
            return araclar[anahtar];
        }

        public List<Arac> TumAraclar()
        {
            return araclar.Values.ToList();
        }

        public List<Arac> MusaitAraclar()
        {
            return araclar.Values.Where(a => a.Durum == AracDurumu.Musait).ToList();
        }

        // Plaka, marka, model veya tür içinde arama yapar.
        public List<Arac> Ara(string metin, bool sadeceMusait)
        {
            List<Arac> liste = sadeceMusait ? MusaitAraclar() : TumAraclar();
            string aranan = (metin ?? "").Trim();

            return liste.Where(a => Iceriyor(a.ToString(), aranan) || Iceriyor(a.Plaka.Replace(" ", ""), aranan)).ToList();
        }

        public int DurumaGoreSayi(AracDurumu durum)
        {
            return araclar.Values.Count(a => a.Durum == durum);
        }

        private static bool Iceriyor(string kaynak, string aranan)
        {
            // Türkçe klavyede "clio" yazınca "Clio", "fiat" yazınca "FIAT" da bulunsun.
            return kaynak.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || kaynak.Contains(aranan, StringComparison.OrdinalIgnoreCase);
        }
    }
}
