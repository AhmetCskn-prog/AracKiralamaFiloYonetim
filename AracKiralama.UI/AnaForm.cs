using AracKiralama.Core.Modeller;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class AnaForm : Form
    {
        private readonly KiralamaSistemi sistem;

        public AnaForm(KiralamaSistemi sistem)
        {
            InitializeComponent();
            this.sistem = sistem;
            dgvAraclar.AutoGenerateColumns = false;
            Listele();
        }

        private Arac SeciliArac
        {
            get
            {
                if (dgvAraclar.CurrentRow == null)
                    return null;
                return (Arac)dgvAraclar.CurrentRow.DataBoundItem;
            }
        }

        private void Listele()
        {
            // Liste yenilenince seçili satır kaybolmasın diye sıra numarası saklanıyor.
            int satir = dgvAraclar.CurrentRow == null ? 0 : dgvAraclar.CurrentRow.Index;
            dgvAraclar.DataSource = sistem.Filo.Ara(txtAra.Text, chkMusait.Checked);
            if (satir < dgvAraclar.Rows.Count)
                dgvAraclar.CurrentCell = dgvAraclar.Rows[satir].Cells[0];

            lblToplam.Text = "Toplam: " + sistem.Filo.ToplamArac;
            lblMusait.Text = "Müsait: " + sistem.Filo.DurumaGoreSayi(AracDurumu.Musait);
            lblKirada.Text = "Kirada: " + sistem.Filo.DurumaGoreSayi(AracDurumu.Kirada);
            lblBakimda.Text = "Bakımda: " + sistem.Filo.DurumaGoreSayi(AracDurumu.Bakimda);
            lblGelir.Text = "Gelir: " + sistem.Kiralamalar.ToplamGelir().ToString("C2");
        }

        private bool AracSecildiMi()
        {
            if (SeciliArac != null)
                return true;
            Mesaj.Hata("Önce listeden bir araç seçiniz.");
            return false;
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void chkMusait_CheckedChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void dgvAraclar_SelectionChanged(object sender, EventArgs e)
        {
            if (SeciliArac != null)
                nudUcret.Value = SeciliArac.GunlukUcret;
        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            using (AracEkleForm form = new AracEkleForm(sistem.Filo))
            {
                form.ShowDialog(this);
            }
            Listele();
        }

        private void btnBakimaAl_Click(object sender, EventArgs e)
        {
            if (!AracSecildiMi()) return;
            try
            {
                SeciliArac.BakimaAl();
                Listele();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnBakimdanCikar_Click(object sender, EventArgs e)
        {
            if (!AracSecildiMi()) return;
            try
            {
                SeciliArac.BakimdanCikar();
                Listele();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (!AracSecildiMi()) return;
            if (!Mesaj.Onay(SeciliArac + " silinsin mi?")) return;
            try
            {
                sistem.Filo.AracSil(SeciliArac.Plaka);
                Listele();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnUcretGuncelle_Click(object sender, EventArgs e)
        {
            if (!AracSecildiMi()) return;
            try
            {
                SeciliArac.GunlukUcret = nudUcret.Value;
                Listele();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnYeniKiralama_Click(object sender, EventArgs e)
        {
            using (KiralamaForm form = new KiralamaForm(sistem))
            {
                form.ShowDialog(this);
            }
            Listele();
        }

        private void btnKiralamalar_Click(object sender, EventArgs e)
        {
            using (KiralamaListesiForm form = new KiralamaListesiForm(sistem.Kiralamalar))
            {
                form.ShowDialog(this);
            }
            Listele();
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            using (MusteriForm form = new MusteriForm(sistem.Musteriler))
            {
                form.ShowDialog(this);
            }
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            using (RaporForm form = new RaporForm(sistem))
            {
                form.ShowDialog(this);
            }
        }
    }
}
