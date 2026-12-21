using AracKiralama.Core.Arayuzler;

namespace AracKiralama.Core.Modeller
{
    public class ElektrikliArac : Arac, IKampanyalanabilir
    {
        private const decimal GunlukSarjBedeli = 150m;
        private int menzil;

        public ElektrikliArac(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int menzil)
            : base(plaka, marka, model, yil, gunlukUcret, kilometre)
        {
            Menzil = menzil;
        }

        public int Menzil
        {
            get { return menzil; }
            private set
            {
                if (value < 100 || value > 1000)
                    throw new ArgumentException("Menzil 100 ile 1000 km arasında olmalıdır.");
                menzil = value;
            }
        }

        public override string TurAdi { get { return "Elektrikli Araç"; } }
        public override string OzellikBilgisi { get { return "Menzil: " + menzil + " km"; } }
        public override int GunlukKmLimiti { get { return 250; } }
        public override decimal KmAsimUcreti { get { return 4m; } }
        public override decimal RiskKatsayisi { get { return 1.2m; } }
        public override int BakimAraligiKm { get { return 20000; } }

        // Günlük ücrete şarj hizmeti bedeli eklenir.
        public override decimal KiraBedeliHesapla(int gun)
        {
            return (GunlukUcret + GunlukSarjBedeli) * gun;
        }

        // Limit, menzilden fazla aşılırsa menzili geçen kısım 2 kat ücretlendirilir.
        public override decimal KmAsimBedeliHesapla(int gidilenKm, int kmLimiti)
        {
            decimal bedel = base.KmAsimBedeliHesapla(gidilenKm, kmLimiti);
            int asilanKm = gidilenKm - kmLimiti;
            if (asilanKm > menzil)
                bedel += (asilanKm - menzil) * KmAsimUcreti;
            return bedel;
        }

        public string KampanyaAciklamasi
        {
            get { return "Çevreci kampanya: 3 gün ve üzeri %15 indirim"; }
        }

        public decimal KampanyaIndirimiHesapla(int gun, decimal kiraBedeli)
        {
            if (gun >= 3) return kiraBedeli * 0.15m;
            return 0;
        }
    }
}
