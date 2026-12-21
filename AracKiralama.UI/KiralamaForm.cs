using AracKiralama.Core.Modeller;
using AracKiralama.Core.Paketler;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class KiralamaForm : Form
    {
        private readonly KiralamaSistemi sistem;

        public KiralamaForm(KiralamaSistemi sistem)
        {
            InitializeComponent();
            this.sistem = sistem;
            cmbMusteri.DataSource = sistem.Musteriler.TumMusteriler();
            cmbArac.DataSource = sistem.Filo.MusaitAraclar();
            cmbPaket.DataSource = sistem.Kiralamalar.Paketler;
            cmbKasko.DataSource = sistem.Kiralamalar.Kaskolar;
            TeklifGoster();
        }

        private void SecimDegisti(object sender, EventArgs e)
        {
            TeklifGoster();
        }

        // Hesaplama Core katmanında yapılır, form sadece sonucu yazar.
        private void TeklifGoster()
        {
            Arac arac = (Arac)cmbArac.SelectedItem;
            KiralamaPaketi paket = (KiralamaPaketi)cmbPaket.SelectedItem;
            KaskoPaketi kasko = (KaskoPaketi)cmbKasko.SelectedItem;
            if (arac == null || paket == null || kasko == null) return;

            lblKampanya.Text = sistem.Kiralamalar.KampanyaBilgisi(arac);
            lblPaketAciklama.Text = paket.Aciklama;
            lblKaskoAciklama.Text = kasko.Aciklama;

            FiyatDetayi fiyat = sistem.Kiralamalar.FiyatTeklifiAl(arac, paket, kasko, (int)nudGun.Value, (int)nudKm.Value);
            lblKira.Text = fiyat.KiraBedeli.ToString("C2");
            lblIndirim.Text = "- " + fiyat.KampanyaIndirimi.ToString("C2");
            lblKmAsim.Text = fiyat.KmAsimBedeli.ToString("C2");
            lblKasko.Text = fiyat.KaskoBedeli.ToString("C2");
            lblKdv.Text = fiyat.Kdv.ToString("C2");
            lblToplam.Text = fiyat.GenelToplam.ToString("C2");
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            try
            {
                Kiralama kiralama = sistem.Kiralamalar.KiralamaBaslat(
                    (Musteri)cmbMusteri.SelectedItem,
                    (Arac)cmbArac.SelectedItem,
                    (KiralamaPaketi)cmbPaket.SelectedItem,
                    (KaskoPaketi)cmbKasko.SelectedItem,
                    (int)nudGun.Value,
                    (int)nudKm.Value);

                Mesaj.Bilgi(kiralama.KiralamaNo + " numaralı kiralama başlatıldı.\nPlanlanan teslim: "
                    + kiralama.PlanlananTeslimTarihi.ToString("dd.MM.yyyy"));
                Close();
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata.Message);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
