using AracKiralama.Core.Arayuzler;
using AracKiralama.Core.Modeller;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class KiralamaListesiForm : Form
    {
        private readonly KiralamaYoneticisi kiralamalar;

        public KiralamaListesiForm(KiralamaYoneticisi kiralamalar)
        {
            InitializeComponent();
            this.kiralamalar = kiralamalar;
            dgvKiralamalar.AutoGenerateColumns = false;
            Listele();
        }

        private Kiralama SeciliKiralama
        {
            get
            {
                if (dgvKiralamalar.CurrentRow == null)
                    return null;
                return (Kiralama)dgvKiralamalar.CurrentRow.DataBoundItem;
            }
        }

        private void Listele()
        {
            int satir = dgvKiralamalar.CurrentRow == null ? 0 : dgvKiralamalar.CurrentRow.Index;
            dgvKiralamalar.DataSource = kiralamalar.TumKiralamalar();
            if (satir < dgvKiralamalar.Rows.Count)
                dgvKiralamalar.CurrentCell = dgvKiralamalar.Rows[satir].Cells[0];
        }

        private bool KiralamaSecildiMi()
        {
            if (SeciliKiralama != null)
                return true;
            Mesaj.Hata("Önce listeden bir kiralama seçiniz.");
            return false;
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (!KiralamaSecildiMi()) return;
            using (TeslimForm form = new TeslimForm(kiralamalar, SeciliKiralama))
            {
                form.ShowDialog(this);
            }
            Listele();
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (!KiralamaSecildiMi()) return;

            IOdenebilir odeme = SeciliKiralama;
            if (!Mesaj.Onay(odeme.OdenecekTutar.ToString("C2") + " tutarında ödeme alınsın mı?")) return;
            try
            {
                odeme.OdemeYap();
                Listele();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
