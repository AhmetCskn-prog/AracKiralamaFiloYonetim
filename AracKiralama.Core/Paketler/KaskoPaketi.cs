using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Paketler
{
    // Kasko paketi iki şeye karar verir: kaskonun fiyatı ve
    // teslimde çıkan hasarın ne kadarını müşterinin ödeyeceği.
    public abstract class KaskoPaketi
    {
        public abstract string Ad { get; }
        public abstract string Aciklama { get; }
        public abstract string HasarKurali { get; }

        public abstract decimal PrimHesapla(Arac arac, int gun);

        public abstract decimal HasarPayiHesapla(decimal hasarTutari);

        public override string ToString()
        {
            return Ad;
        }
    }
}
