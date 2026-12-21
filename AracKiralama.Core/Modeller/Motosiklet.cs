namespace AracKiralama.Core.Modeller
{
    public class Motosiklet : Arac
    {
        private int motorHacmi;

        public Motosiklet(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int motorHacmi)
            : base(plaka, marka, model, yil, gunlukUcret, kilometre)
        {
            MotorHacmi = motorHacmi;
        }

        public int MotorHacmi
        {
            get { return motorHacmi; }
            private set
            {
                if (value < 50 || value > 2500)
                    throw new ArgumentException("Motor hacmi 50 ile 2500 cc arasında olmalıdır.");
                motorHacmi = value;
            }
        }

        public override string TurAdi { get { return "Motosiklet"; } }
        public override string OzellikBilgisi { get { return "Motor: " + motorHacmi + " cc"; } }
        public override int GunlukKmLimiti { get { return 200; } }
        public override decimal KmAsimUcreti { get { return 3m; } }
        public override decimal RiskKatsayisi { get { return 1.5m; } }
        public override int BakimAraligiKm { get { return 6000; } }
        public override int MinimumEhliyetYili { get { return 2; } }

        // 600 cc ve üzeri motosikletlerde %15 fark alınır.
        public override decimal KiraBedeliHesapla(int gun)
        {
            decimal bedel = GunlukUcret * gun;
            if (motorHacmi >= 600)
                bedel = bedel * 1.15m;
            return bedel;
        }
    }
}
