using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    public class GenisKasko : KaskoPaketi
    {
        private const decimal Muafiyet = 5000m;

        public override string Ad { get { return "Geniş Kasko"; } }
        public override string Aciklama { get { return "Günlük ücretin %10'u x risk katsayısı"; } }
        public override string HasarKurali { get { return "Müşteri en fazla 5.000 TL öder"; } }

        public override decimal PrimHesapla(Arac arac, int gun)
        {
            return arac.GunlukUcret * 0.10m * gun * arac.RiskKatsayisi;
        }

        public override decimal HasarPayiHesapla(decimal hasarTutari)
        {
            return Math.Min(hasarTutari, Muafiyet);
        }
    }
}
