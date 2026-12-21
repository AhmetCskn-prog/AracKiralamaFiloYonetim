using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    public class SinirsizKmPaketi : KiralamaPaketi
    {
        public override string Ad { get { return "Sınırsız Km Paketi"; } }
        public override string Aciklama { get { return "Kira %25 daha pahalıdır, km aşım ücreti alınmaz."; } }

        public override decimal KiraBedeliUygula(decimal kiraBedeli)
        {
            return kiraBedeli * 1.25m;
        }

        public override int KmLimitiHesapla(Arac arac, int gun)
        {
            return int.MaxValue;
        }
    }
}
