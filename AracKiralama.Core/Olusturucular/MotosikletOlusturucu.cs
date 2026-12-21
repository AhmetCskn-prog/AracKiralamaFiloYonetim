using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Olusturucular
{
    public class MotosikletOlusturucu : AracOlusturucu
    {
        public override string TurAdi { get { return "Motosiklet"; } }
        public override string OzelAlanEtiketi { get { return "Motor hacmi (cc):"; } }
        public override int VarsayilanDeger { get { return 250; } }

        public override Arac Olustur(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre, int ozelDeger)
        {
            return new Motosiklet(plaka, marka, model, yil, gunlukUcret, kilometre, ozelDeger);
        }
    }
}
