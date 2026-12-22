using AracKiralama.Core.Olusturucular;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class MusteriSayfasi : UserControl, ISayfa
    {
        private readonly MusteriYoneticisi musteriler;

        public MusteriSayfasi(MusteriYoneticisi musteriler)
        {
            InitializeComponent();
            this.musteriler = musteriler;
            dgvMusteriler.AutoGenerateColumns = false;
            dtpEhliyet.MaxDate = DateTime.Today;
            cmbTur.DataSource = musteriler.MusteriTurleri;
        }

        public void Yenile()
        {
            dgvMusteriler.DataSource = musteriler.TumMusteriler();
        }

        // Etiketler seçilen türün nesnesinden okunuyor, formda tür kontrolü yapılmıyor.
        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            MusteriOlusturucu tur = (MusteriOlusturucu)cmbTur.SelectedItem;
            lblKimlik.Text = tur.KimlikEtiketi;
            lblAd.Text = tur.AdEtiketi;
            txtKimlik.MaxLength = tur.KimlikUzunlugu;
            txtFirma.Enabled = tur.EkAlanVarMi;
            txtFirma.Clear();
            hataGosterici.Clear();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!AlanlarDoluMu()) return;
            try
            {
                MusteriOlusturucu tur = (MusteriOlusturucu)cmbTur.SelectedItem;
                musteriler.MusteriEkle(tur.Olustur(txtKimlik.Text, txtAd.Text, txtTel.Text, dtpEhliyet.Value, txtFirma.Text));
                Yenile();
                txtKimlik.Clear();
                txtAd.Clear();
                txtTel.Clear();
                txtFirma.Clear();
                txtKimlik.Focus();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private bool AlanlarDoluMu()
        {
            hataGosterici.Clear();
            bool tamam = true;
            foreach (TextBox kutu in new List<TextBox> { txtKimlik, txtAd, txtTel, txtFirma })
            {
                // Kapalı kutu (bireyselde firma adı) kontrol edilmez.
                if (kutu.Enabled && string.IsNullOrWhiteSpace(kutu.Text))
                {
                    hataGosterici.SetError(kutu, "Bu alan boş bırakılamaz.");
                    tamam = false;
                }
            }
            return tamam;
        }

        // Kimlik no ve telefon kutularına harf yazılmasını engeller.
        private void SadeceRakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
