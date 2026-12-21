using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    public class ElektrikliAracOlusturucu : AracOlusturucu
    {
        public override string TurAdi { get { return "Elektrikli Araç"; } }
        public override string OzelAlanEtiketi { get { return "Menzil (km):"; } }
        public override int VarsayilanDeger { get { return 400; } }

        public override Arac Olustur(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int ozelDeger)
        {
            return new ElektrikliArac(plaka, marka, model, yil, gunlukUcret, kilometre, ozelDeger);
        }
    }
}
