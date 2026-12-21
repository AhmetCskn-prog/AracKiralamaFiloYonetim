namespace AracKiralama.Core.Modeller
{
    // Hesaplanan ücretin kalemlerini tutar. Oluşturulduktan sonra değiştirilemez.
    public class FiyatDetayi
    {
        private const decimal KdvOrani = 0.20m;

        private readonly decimal kiraBedeli;
        private readonly decimal kampanyaIndirimi;
        private readonly decimal kmAsimBedeli;
        private readonly decimal kaskoBedeli;
        private readonly decimal gecikmeBedeli;

        public FiyatDetayi(decimal kiraBedeli, decimal kampanyaIndirimi, decimal kmAsimBedeli, decimal kaskoBedeli, decimal gecikmeBedeli)
        {
            if (kiraBedeli < 0 || kampanyaIndirimi < 0 || kmAsimBedeli < 0 || kaskoBedeli < 0 || gecikmeBedeli < 0)
                throw new ArgumentException("Fiyat kalemleri negatif olamaz.");
            if (kampanyaIndirimi > kiraBedeli)
                throw new ArgumentException("İndirim kira bedelinden büyük olamaz.");

            this.kiraBedeli = Yuvarla(kiraBedeli);
            this.kampanyaIndirimi = Yuvarla(kampanyaIndirimi);
            this.kmAsimBedeli = Yuvarla(kmAsimBedeli);
            this.kaskoBedeli = Yuvarla(kaskoBedeli);
            this.gecikmeBedeli = Yuvarla(gecikmeBedeli);
        }

        public decimal KiraBedeli { get { return kiraBedeli; } }
        public decimal KampanyaIndirimi { get { return kampanyaIndirimi; } }
        public decimal KmAsimBedeli { get { return kmAsimBedeli; } }
        public decimal KaskoBedeli { get { return kaskoBedeli; } }
        public decimal GecikmeBedeli { get { return gecikmeBedeli; } }

        public decimal AraToplam
        {
            get { return kiraBedeli - kampanyaIndirimi + kmAsimBedeli + kaskoBedeli + gecikmeBedeli; }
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
