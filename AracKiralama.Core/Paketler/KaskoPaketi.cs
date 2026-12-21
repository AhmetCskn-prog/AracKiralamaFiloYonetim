using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    public abstract class KaskoPaketi
    {
        public abstract string Ad { get; }
        public abstract string Aciklama { get; }

        public abstract decimal PrimHesapla(Arac arac, int gun);

        public override string ToString()
        {
            return Ad;
        }
    }
}
