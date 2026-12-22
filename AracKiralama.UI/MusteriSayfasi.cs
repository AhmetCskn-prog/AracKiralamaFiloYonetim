using AracKiralama.Core.Modeller;
using AracKiralama.Core.Olusturucular;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class MusteriSayfasi : UserControl, ISayfa
    {
        private readonly KiralamaSistemi sistem;

        public MusteriSayfasi(KiralamaSistemi sistem)
        {
            InitializeComponent();
            this.sistem = sistem;
            dgvMusteriler.AutoGenerateColumns = false;
            dtpEhliyet.MaxDate = DateTime.Today;
            cmbTur.DataSource = sistem.Musteriler.MusteriTurleri;
        }

        private Musteri SeciliMusteri
        {
            get
            {
                if (dgvMusteriler.CurrentRow == null)
                    return null;
                return (Musteri)dgvMusteriler.CurrentRow.DataBoundItem;
            }
        }

        public void Yenile()
        {
            dgvMusteriler.DataSource = sistem.Musteriler.Ara(txtAra.Text);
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
                sistem.Musteriler.MusteriEkle(tur.Olustur(txtKimlik.Text, txtAd.Text, txtTel.Text, dtpEhliyet.Value, txtFirma.Text));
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

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (SeciliMusteri == null)
            {
                Mesaj.Hata("Önce listeden bir müşteri seçiniz.");
                return;
            }
            if (!Mesaj.Onay(SeciliMusteri.GorunenAd + " silinsin mi?")) return;
            try
            {
                sistem.MusteriSil(SeciliMusteri);
                Yenile();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Yenile();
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
