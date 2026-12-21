using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    public class OtomobilOlusturucu : AracOlusturucu
    {
        public override string TurAdi { get { return "Otomobil"; } }
        public override string OzelAlanEtiketi { get { return "Bagaj hacmi (L):"; } }
        public override int VarsayilanDeger { get { return 450; } }

        public override Arac Olustur(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int ozelDeger)
        {
            return new Otomobil(plaka, marka, model, yil, gunlukUcret, kilometre, ozelDeger);
        }
    }
}
