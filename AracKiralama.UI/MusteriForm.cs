using AracKiralama.Core.Modeller;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class MusteriForm : Form
    {
        private readonly MusteriYoneticisi musteriler;

        public MusteriForm(MusteriYoneticisi musteriler)
        {
            InitializeComponent();
            this.musteriler = musteriler;
            dgvMusteriler.AutoGenerateColumns = false;
            dtpEhliyet.MaxDate = DateTime.Today;
            Listele();
        }

        private void Listele()
        {
            dgvMusteriler.DataSource = musteriler.TumMusteriler();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!AlanlarDoluMu()) return;
            try
            {
                musteriler.MusteriEkle(new Musteri(txtTc.Text, txtAd.Text, txtTel.Text, dtpEhliyet.Value));
                Listele();
                txtTc.Clear();
                txtAd.Clear();
                txtTel.Clear();
                txtTc.Focus();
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
            foreach (TextBox kutu in new List<TextBox> { txtTc, txtAd, txtTel })
            {
                if (string.IsNullOrWhiteSpace(kutu.Text))
                {
                    hataGosterici.SetError(kutu, "Bu alan boş bırakılamaz.");
                    tamam = false;
                }
            }
            return tamam;
        }

        // T.C. no ve telefon kutularına harf yazılmasını engeller.
        private void SadeceRakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
