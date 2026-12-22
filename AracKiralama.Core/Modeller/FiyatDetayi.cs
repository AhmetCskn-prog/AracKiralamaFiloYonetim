namespace AracKiralama.Core.Modeller
{
    // Hesaplanan ücretin kalemlerini tutar. Oluşturulduktan sonra değiştirilemez.
    public class FiyatDetayi
    {
        private const decimal KdvOrani = 0.20m;

        private readonly decimal kiraBedeli;
        private readonly decimal kampanyaIndirimi;
        private readonly decimal musteriIndirimi;
        private readonly decimal kmAsimBedeli;
        private readonly decimal kaskoBedeli;
        private readonly decimal gecikmeBedeli;
        private readonly decimal hasarBedeli;

        public FiyatDetayi(decimal kiraBedeli, decimal kampanyaIndirimi, decimal musteriIndirimi, decimal kmAsimBedeli,
            decimal kaskoBedeli, decimal gecikmeBedeli, decimal hasarBedeli)
        {
            if (kiraBedeli < 0 || kampanyaIndirimi < 0 || musteriIndirimi < 0 || kmAsimBedeli < 0
                || kaskoBedeli < 0 || gecikmeBedeli < 0 || hasarBedeli < 0)
                throw new ArgumentException("Fiyat kalemleri negatif olamaz.");
            if (kampanyaIndirimi + musteriIndirimi > kiraBedeli)
                throw new ArgumentException("İndirimler kira bedelinden büyük olamaz.");

            this.kiraBedeli = Yuvarla(kiraBedeli);
            this.kampanyaIndirimi = Yuvarla(kampanyaIndirimi);
            this.musteriIndirimi = Yuvarla(musteriIndirimi);
            this.kmAsimBedeli = Yuvarla(kmAsimBedeli);
            this.kaskoBedeli = Yuvarla(kaskoBedeli);
            this.gecikmeBedeli = Yuvarla(gecikmeBedeli);
            this.hasarBedeli = Yuvarla(hasarBedeli);
        }

        public decimal KiraBedeli { get { return kiraBedeli; } }
        public decimal KampanyaIndirimi { get { return kampanyaIndirimi; } }
        public decimal MusteriIndirimi { get { return musteriIndirimi; } }
        public decimal KmAsimBedeli { get { return kmAsimBedeli; } }
        public decimal KaskoBedeli { get { return kaskoBedeli; } }
        public decimal GecikmeBedeli { get { return gecikmeBedeli; } }
        public decimal HasarBedeli { get { return hasarBedeli; } }

        public decimal AraToplam
        {
            get
            {
                return kiraBedeli - kampanyaIndirimi - musteriIndirimi + kmAsimBedeli
                    + kaskoBedeli + gecikmeBedeli + hasarBedeli;
            }
        }

        public decimal Kdv
        {
            get { return Yuvarla(AraToplam * KdvOrani); }
        }

        public decimal GenelToplam
        {
            get { return AraToplam + Kdv; }
        }

        private static decimal Yuvarla(decimal tutar)
        {
            return Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
        }
    }
}
