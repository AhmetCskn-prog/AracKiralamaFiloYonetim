using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class RaporSayfasi : UserControl, ISayfa
    {
        private readonly KiralamaSistemi sistem;

        public RaporSayfasi(KiralamaSistemi sistem)
        {
            InitializeComponent();
            this.sistem = sistem;
        }

        public void Yenile()
        {
            txtRapor.Text = sistem.Raporlar.ListeRaporu("FİLO RAPORU", sistem.Filo.TumAraclar());
        }

        private void btnFilo_Click(object sender, EventArgs e)
        {
            Yenile();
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
            if (dosyaKaydet.ShowDialog(FindForm()) != DialogResult.OK) return;
            try
            {
                sistem.Raporlar.DosyayaKaydet(dosyaKaydet.FileName, txtRapor.Text);
                Mesaj.Bilgi("Rapor kaydedildi.");
            }
            catch (Exception hata)
            {
                Mesaj.Hata("Dosya kaydedilemedi: " + hata.Message);
            }
        }
    }
}
