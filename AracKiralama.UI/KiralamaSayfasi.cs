using AracKiralama.Core.Arayuzler;
using AracKiralama.Core.Modeller;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class KiralamaSayfasi : UserControl, ISayfa
    {
        private readonly KiralamaSistemi sistem;

        public KiralamaSayfasi(KiralamaSistemi sistem)
        {
            InitializeComponent();
            this.sistem = sistem;
            dgvKiralamalar.AutoGenerateColumns = false;
            // Pencere başka ölçekli bir ekrana taşınırsa ölçekleme bittikten sonra tekrar hizala.
            DpiChangedAfterParent += (s, e) => BeginInvoke(new Action(TutarlariHizala));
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

        public void Yenile()
        {
            int satir = dgvKiralamalar.CurrentRow == null ? 0 : dgvKiralamalar.CurrentRow.Index;
            dgvKiralamalar.DataSource = sistem.Kiralamalar.Listele(chkAcik.Checked);
            if (satir < dgvKiralamalar.Rows.Count)
                dgvKiralamalar.CurrentCell = dgvKiralamalar.Rows[satir].Cells[0];
            DetayGoster();
        }

        // Seçili kiralamanın ücret kalemlerini sağdaki kutuda gösterir.
        private void DetayGoster()
        {
            Kiralama kiralama = SeciliKiralama;
            grpDetay.Visible = kiralama != null;
            if (kiralama == null) return;

            FiyatDetayi fiyat = kiralama.Fiyat;
            lblDetayBaslik.Text = "#" + kiralama.KiralamaNo + "  " + kiralama.AracBilgisi;
            lblDetayPaket.Text = kiralama.PaketAdi + ", " + kiralama.KaskoAdi + ", " + kiralama.GunSayisi + " gün";
            lblKira.Text = fiyat.KiraBedeli.ToString("C2");
            lblKampanya.Text = "- " + fiyat.KampanyaIndirimi.ToString("C2");
            lblMusteriIndirimi.Text = "- " + fiyat.MusteriIndirimi.ToString("C2");
            lblKmAsim.Text = fiyat.KmAsimBedeli.ToString("C2");
            lblKasko.Text = fiyat.KaskoBedeli.ToString("C2");
            lblGecikme.Text = fiyat.GecikmeBedeli.ToString("C2");
            lblHasar.Text = fiyat.HasarBedeli.ToString("C2");
            lblKdv.Text = fiyat.Kdv.ToString("C2");
            lblToplam.Text = kiralama.OdenecekTutar.ToString("C2");
            lblDetayDurum.Text = "Durum: " + kiralama.DurumMetni;
            TutarlariHizala();
        }

        // Ekran ölçeği (DPI) değişince tutarlar kutunun dışına taşmasın diye
        // sağdaki tutar etiketleri kutunun o anki genişliğine göre yerleştirilir.
        private void TutarlariHizala()
        {
            int bosluk = lblDetayBaslik.Left;
            int orta = grpDetay.ClientSize.Width / 2;
            int sagKenar = grpDetay.ClientSize.Width - bosluk;

            Label[] tutarlar = { lblKira, lblKampanya, lblMusteriIndirimi, lblKmAsim, lblKasko,
                                 lblGecikme, lblHasar, lblKdv, lblToplam };
            foreach (Label etiket in tutarlar)
            {
                etiket.Left = orta;
                etiket.Width = sagKenar - orta;
            }
        }

        private bool KiralamaSecildiMi()
        {
            if (SeciliKiralama != null)
                return true;
            Mesaj.Hata("Önce listeden bir kiralama seçiniz.");
            return false;
        }

        private void dgvKiralamalar_CurrentCellChanged(object sender, EventArgs e)
        {
            DetayGoster();
        }

        private void dgvKiralamalar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            Kiralama kiralama = (Kiralama)dgvKiralamalar.Rows[e.RowIndex].DataBoundItem;
            e.CellStyle.BackColor = Tema.KiralamaSatirRenkleri[kiralama.Durum];
        }

        private void chkAcik_CheckedChanged(object sender, EventArgs e)
        {
            Yenile();
        }

        private void btnYeniKiralama_Click(object sender, EventArgs e)
        {
            using (KiralamaForm form = new KiralamaForm(sistem))
            {
                form.ShowDialog(FindForm());
            }
            Yenile();
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (!KiralamaSecildiMi()) return;
            if (!SeciliKiralama.DevamEdiyorMu)
            {
                Mesaj.Hata("Bu kiralama devam etmiyor, araç teslim alınamaz.");
                return;
            }
            using (TeslimForm form = new TeslimForm(sistem.Kiralamalar, SeciliKiralama))
            {
                form.ShowDialog(FindForm());
            }
            Yenile();
        }

        private void btnIptalEt_Click(object sender, EventArgs e)
        {
            if (!KiralamaSecildiMi()) return;
            try
            {
                // Onay sadece iptal edilebilecek kiralamada sorulur, diğerlerinde Core hata mesajı verir.
                if (SeciliKiralama.DevamEdiyorMu && !Mesaj.Onay(SeciliKiralama.KiralamaNo + " numaralı kiralama iptal edilsin mi?"))
                    return;
                sistem.Kiralamalar.KiralamaIptalEt(SeciliKiralama);
                Yenile();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (!KiralamaSecildiMi()) return;

            IOdenebilir odeme = SeciliKiralama;
            try
            {
                // Onay sadece ödeme bekleyen kiralamada sorulur, diğerlerinde Core hata mesajı verir.
                if (SeciliKiralama.OdemeBekliyorMu && !Mesaj.Onay(odeme.OdenecekTutar.ToString("C2") + " tutarında ödeme alınsın mı?"))
                    return;
                odeme.OdemeYap();
                Yenile();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }
    }
}
