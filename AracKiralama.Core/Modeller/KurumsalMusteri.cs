namespace AracKiralama.Core.Modeller
{
    public class KurumsalMusteri : Musteri
    {
        private const decimal IndirimOrani = 0.15m;
        private string vergiNo;
        private string firmaAdi;

        // Ad soyad alanında aracı kullanacak firma yetkilisi tutulur.
        public KurumsalMusteri(string vergiNo, string firmaAdi, string yetkiliAdSoyad, string telefon, DateTime ehliyetTarihi)
            : base(yetkiliAdSoyad, telefon, ehliyetTarihi)
        {
            VergiNo = vergiNo;
            FirmaAdi = firmaAdi;
        }

        public string VergiNo
        {
            get { return vergiNo; }
            private set
            {
                string temiz = (value ?? "").Trim();
                if (temiz.Length != 10 || !SadeceRakamMi(temiz))
                    throw new ArgumentException("Vergi numarası 10 haneli olmalıdır.");
                vergiNo = temiz;
            }
        }

        public string FirmaAdi
        {
            get { return firmaAdi; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                    throw new ArgumentException("Firma adı boş bırakılamaz.");
                firmaAdi = value.Trim();
            }
        }

        public override string KimlikNo { get { return vergiNo; } }
        public override string MusteriTuru { get { return "Kurumsal"; } }
        public override string IndirimAciklamasi { get { return "Kurumsal anlaşma: %15 indirim"; } }

        public override string GorunenAd
        {
            get { return firmaAdi + " - " + AdSoyad; }
        }

        public override decimal IndirimHesapla(decimal kiraBedeli)
        {
            return kiraBedeli * IndirimOrani;
        }
    }
}
