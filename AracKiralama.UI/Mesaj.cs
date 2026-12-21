namespace AracKiralama.UI
{
    // Formlarda sürekli MessageBox ayarı yazmamak için
    public static class Mesaj
    {
        public static void Hata(string metin)
        {
            MessageBox.Show(metin, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Bilgi(string metin)
        {
            MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Onay(string metin)
        {
            return MessageBox.Show(metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
