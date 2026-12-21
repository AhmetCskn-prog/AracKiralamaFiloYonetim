using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class RaporForm : Form
    {
        private readonly KiralamaSistemi sistem;

        public RaporForm(KiralamaSistemi sistem)
        {
            InitializeComponent();
            this.sistem = sistem;
            FiloRaporuGoster();
        }

        private void FiloRaporuGoster()
        {
            txtRapor.Text = sistem.Raporlar.ListeRaporu("FİLO RAPORU", sistem.Filo.TumAraclar());
        }

        private void btnFilo_Click(object sender, EventArgs e)
        {
            FiloRaporuGoster();
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            txtRapor.Text = sistem.Raporlar.ListeRaporu("MÜŞTERİ RAPORU", sistem.Musteriler.TumMusteriler());
        }

        private void btnKiralama_Click(object sender, EventArgs e)
        {
            txtRapor.Text = sistem.Raporlar.ListeRaporu("KİRALAMA RAPORU", sistem.Kiralamalar.TumKiralamalar());
        }

        private void btnGelir_Click(object sender, EventArgs e)
        {
            txtRapor.Text = sistem.Raporlar.GelirRaporu(sistem.Kiralamalar.TureGoreGelir());
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (dosyaKaydet.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                File.WriteAllText(dosyaKaydet.FileName, txtRapor.Text);
                Mesaj.Bilgi("Rapor kaydedildi.");
            }
            catch (Exception hata)
            {
                Mesaj.Hata("Dosya kaydedilemedi: " + hata.Message);
            }
        }
    }
}
