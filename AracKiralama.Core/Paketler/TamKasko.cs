using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    public class TamKasko : KaskoPaketi
    {
        private const decimal DosyaUcreti = 500m;

        public override string Ad { get { return "Tam Kasko"; } }
        public override string Aciklama { get { return "Günlük ücretin %15'i x risk katsayısı + 500 TL"; } }
        public override string HasarKurali { get { return "Hasarın tamamını kasko karşılar"; } }

        public override decimal PrimHesapla(Arac arac, int gun)
        {
            return arac.GunlukUcret * 0.15m * gun * arac.RiskKatsayisi + DosyaUcreti;
        }

        public override decimal HasarPayiHesapla(decimal hasarTutari)
        {
            return 0;
        }
    }
}
