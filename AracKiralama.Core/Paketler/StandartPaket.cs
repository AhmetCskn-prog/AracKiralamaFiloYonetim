namespace AracKiralama.Core.Paketler
{
    public class StandartPaket : KiralamaPaketi
    {
        public override string Ad { get { return "Standart Paket"; } }
        public override string Aciklama { get { return "Aracın normal km limiti ve normal fiyatı geçerlidir."; } }

        public override decimal KiraBedeliUygula(decimal kiraBedeli)
        {
            return kiraBedeli;
        }
    }
}
