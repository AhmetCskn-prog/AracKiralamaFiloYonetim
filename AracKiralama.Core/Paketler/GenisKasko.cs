using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    public class GenisKasko : KaskoPaketi
    {
        public override string Ad { get { return "Geniş Kasko"; } }
        public override string Aciklama { get { return "Günlük ücretin %10'u x risk katsayısı"; } }

        public override decimal PrimHesapla(Arac arac, int gun)
        {
            return arac.GunlukUcret * 0.10m * gun * arac.RiskKatsayisi;
        }
    }
}
