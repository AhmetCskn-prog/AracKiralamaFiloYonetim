using AracKiralama.Core.Modeller;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class FiloSayfasi : UserControl, ISayfa
    {
        private readonly KiralamaSistemi sistem;

        public FiloSayfasi(KiralamaSistemi sistem)
        {
            InitializeComponent();
            this.sistem = sistem;
            dgvAraclar.AutoGenerateColumns = false;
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

        public void Yenile()
        {
            // Liste yenilenince seçili satır kaybolmasın diye sıra numarası saklanıyor.
            int satir = dgvAraclar.CurrentRow == null ? 0 : dgvAraclar.CurrentRow.Index;
            dgvAraclar.DataSource = sistem.Filo.Ara(txtAra.Text, chkMusait.Checked);
            if (satir < dgvAraclar.Rows.Count)
                dgvAraclar.CurrentCell = dgvAraclar.Rows[satir].Cells[0];

            lblToplamDeger.Text = sistem.Filo.ToplamArac.ToString();
            lblMusaitDeger.Text = sistem.Filo.DurumaGoreSayi(AracDurumu.Musait).ToString();
            lblKiradaDeger.Text = sistem.Filo.DurumaGoreSayi(AracDurumu.Kirada).ToString();
            lblBakimdaDeger.Text = sistem.Filo.DurumaGoreSayi(AracDurumu.Bakimda).ToString();
            lblGelirDeger.Text = sistem.Kiralamalar.ToplamGelir().ToString("C0");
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
            Yenile();
        }

        private void chkMusait_CheckedChanged(object sender, EventArgs e)
        {
            Yenile();
        }

        private void dgvAraclar_CurrentCellChanged(object sender, EventArgs e)
        {
            if (SeciliArac != null)
                nudUcret.Value = SeciliArac.GunlukUcret;
        }

        private void dgvAraclar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            Arac arac = (Arac)dgvAraclar.Rows[e.RowIndex].DataBoundItem;
            e.CellStyle.BackColor = Tema.AracSatirRenkleri[arac.Durum];
        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            using (AracEkleForm form = new AracEkleForm(sistem.Filo))
            {
                form.ShowDialog(FindForm());
            }
            Yenile();
        }

        private void btnBakimaAl_Click(object sender, EventArgs e)
        {
            if (!AracSecildiMi()) return;
            try
            {
                SeciliArac.BakimaAl();
                Yenile();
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
                Yenile();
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
                Yenile();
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
                Yenile();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }
    }
}
