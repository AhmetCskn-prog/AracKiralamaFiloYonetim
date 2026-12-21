using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    public class TemelKasko : KaskoPaketi
    {
        public override string Ad { get { return "Temel Kasko"; } }
        public override string Aciklama { get { return "Günlük 100 TL x risk katsayısı"; } }

        public override decimal PrimHesapla(Arac arac, int gun)
        {
            return 100m * gun * arac.RiskKatsayisi;
        }
    }
}
