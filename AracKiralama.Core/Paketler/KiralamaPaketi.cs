using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    // Kiralama paketi hem kira bedelini hem de km limitini etkiler.
    public abstract class KiralamaPaketi
    {
        public abstract string Ad { get; }
        public abstract string Aciklama { get; }

        public abstract decimal KiraBedeliUygula(decimal kiraBedeli);

        public virtual int KmLimitiHesapla(Arac arac, int gun)
        {
            return arac.GunlukKmLimiti * gun;
        }

        public override string ToString()
        {
            return Ad;
        }
    }
}
