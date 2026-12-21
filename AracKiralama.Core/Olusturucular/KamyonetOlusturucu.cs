using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    public class KamyonetOlusturucu : AracOlusturucu
    {
        public override string TurAdi { get { return "Kamyonet"; } }
        public override string OzelAlanEtiketi { get { return "Yük kapasitesi (kg):"; } }
        public override int VarsayilanDeger { get { return 1000; } }

        public override Arac Olustur(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int ozelDeger)
        {
            return new Kamyonet(plaka, marka, model, yil, gunlukUcret, kilometre, ozelDeger);
        }
    }
}
