using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    public class EkonomikPaket : KiralamaPaketi
    {
        public override string Ad { get { return "Ekonomik Paket"; } }
        public override string Aciklama { get { return "Kira %10 daha ucuzdur, km limiti yarıya iner."; } }

        public override decimal KiraBedeliUygula(decimal kiraBedeli)
        {
            return kiraBedeli * 0.90m;
        }

        public override int KmLimitiHesapla(Arac arac, int gun)
        {
            return base.KmLimitiHesapla(arac, gun) / 2;
        }
    }
}
