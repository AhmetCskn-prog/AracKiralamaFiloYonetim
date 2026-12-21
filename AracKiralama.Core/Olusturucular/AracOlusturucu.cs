using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    // Araç ekleme formunda tür seçimi için kullanılır.
    // Form hangi türün seçildiğini bilmez, sadece Olustur() metodunu çağırır.
    // Böylece formda if/switch ile tür kontrolü yapmaya gerek kalmaz.
    public abstract class AracOlusturucu
    {
        public abstract string TurAdi { get; }
        public abstract string OzelAlanEtiketi { get; }
        public abstract int VarsayilanDeger { get; }

        public abstract Arac Olustur(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int ozelDeger);

        public override string ToString()
        {
            return TurAdi;
        }
    }
}
