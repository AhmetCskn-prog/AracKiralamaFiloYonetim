using AracKiralama.Core.Arayuzler;

namespace AracKiralama.Core.Modeller
{
    public class Otomobil : Arac, IKampanyalanabilir
    {
        private int bagajHacmi;

        public Otomobil(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int bagajHacmi)
            : base(plaka, marka, model, yil, gunlukUcret, kilometre)
        {
            BagajHacmi = bagajHacmi;
        }

        public int BagajHacmi
        {
            get { return bagajHacmi; }
            private set
            {
                if (value < 100 || value > 1000)
                    throw new ArgumentException("Bagaj hacmi 100 ile 1000 litre arasında olmalıdır.");
                bagajHacmi = value;
            }
        }

        public override string TurAdi { get { return "Otomobil"; } }
        public override string OzellikBilgisi { get { return "Bagaj: " + bagajHacmi + " L"; } }
        public override int GunlukKmLimiti { get { return 300; } }
        public override decimal KmAsimUcreti { get { return 5m; } }
        public override decimal RiskKatsayisi { get { return 1.0m; } }
        public override int BakimAraligiKm { get { return 15000; } }

        // Geniş bagajlı otomobillerde %10 fark alınır.
        public override decimal KiraBedeliHesapla(int gun)
        {
            decimal bedel = GunlukUcret * gun;
            if (bagajHacmi >= 500)
                bedel = bedel * 1.10m;
            return bedel;
        }

        public string KampanyaAciklamasi
        {
            get { return "7 gün ve üzeri %10, 30 gün ve üzeri %20 indirim"; }
        }

        public decimal KampanyaIndirimiHesapla(int gun, decimal kiraBedeli)
        {
            if (gun >= 30) return kiraBedeli * 0.20m;
            if (gun >= 7) return kiraBedeli * 0.10m;
            return 0;
        }
    }
}
