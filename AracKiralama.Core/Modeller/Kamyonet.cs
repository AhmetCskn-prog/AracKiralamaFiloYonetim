namespace AracKiralama.Core.Modeller
{
    public class Kamyonet : Arac
    {
        private int yukKapasitesi;

        public Kamyonet(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int yukKapasitesi)
            : base(plaka, marka, model, yil, gunlukUcret, kilometre)
        {
            YukKapasitesi = yukKapasitesi;
        }

        public int YukKapasitesi
        {
            get { return yukKapasitesi; }
            private set
            {
                if (value < 300 || value > 3500)
                    throw new ArgumentException("Yük kapasitesi 300 ile 3500 kg arasında olmalıdır.");
                yukKapasitesi = value;
            }
        }

        public override string TurAdi { get { return "Kamyonet"; } }
        public override string OzellikBilgisi { get { return "Yük: " + yukKapasitesi + " kg"; } }
        public override int GunlukKmLimiti { get { return 250; } }
        public override decimal KmAsimUcreti { get { return 8m; } }
        public override decimal RiskKatsayisi { get { return 1.3m; } }
        public override int BakimAraligiKm { get { return 10000; } }
        public override int MinimumEhliyetYili { get { return 3; } }

        // Günlük ücrete, kapasitenin her tam 100 kg'ı için günlük 20 TL eklenir.
        public override decimal KiraBedeliHesapla(int gun)
        {
            decimal yukFarki = (yukKapasitesi / 100) * 20m;
            return (GunlukUcret + yukFarki) * gun;
        }

        // Kamyonet geç gelirse nakliye işleri aksadığı için gecikme 2 kat sayılır.
        public override decimal GecikmeBedeliHesapla(int gecikmeGunu)
        {
            return gecikmeGunu * GunlukUcret * 2m;
        }
    }
}
