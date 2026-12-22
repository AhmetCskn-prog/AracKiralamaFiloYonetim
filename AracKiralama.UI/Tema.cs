using AracKiralama.Core.Modeller;

namespace AracKiralama.UI
{
    // Formlarda ortak kullanılan renkler
    public static class Tema
    {
        public static readonly Color MenuArkaPlan = Color.FromArgb(30, 41, 59);
        public static readonly Color MenuSecili = Color.FromArgb(13, 148, 136);

        // Satır rengi duruma göre sözlükten alınıyor, böylece if/switch yazmaya gerek kalmıyor.
        public static readonly Dictionary<AracDurumu, Color> AracSatirRenkleri = new Dictionary<AracDurumu, Color>
        {
            { AracDurumu.Musait, Color.White },
            { AracDurumu.Kirada, Color.FromArgb(255, 237, 213) },
            { AracDurumu.Bakimda, Color.FromArgb(226, 232, 240) }
        };

        public static readonly Dictionary<KiralamaDurumu, Color> KiralamaSatirRenkleri = new Dictionary<KiralamaDurumu, Color>
        {
            { KiralamaDurumu.Aktif, Color.FromArgb(255, 237, 213) },
            { KiralamaDurumu.TeslimAlindi, Color.FromArgb(254, 249, 195) },
            { KiralamaDurumu.Odendi, Color.FromArgb(220, 252, 231) },
            { KiralamaDurumu.Iptal, Color.FromArgb(241, 245, 249) }
        };
    }
}
