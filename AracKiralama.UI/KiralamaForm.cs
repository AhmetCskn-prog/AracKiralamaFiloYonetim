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

            // Müşteri veya müsait araç yoksa kiralama başlatılamaz.
            btnKirala.Enabled = cmbMusteri.Items.Count > 0 && cmbArac.Items.Count > 0;
            TeklifGoster();
            Load += (s, e) => TutarlariHizala();
        }

        private void SecimDegisti(object sender, EventArgs e)
        {
            TeklifGoster();
        }

        // Hesaplama Core katmanında yapılır, form sadece sonucu yazar.
        private void TeklifGoster()
        {
            Musteri musteri = (Musteri)cmbMusteri.SelectedItem;
            Arac arac = (Arac)cmbArac.SelectedItem;
            KiralamaPaketi paket = (KiralamaPaketi)cmbPaket.SelectedItem;
            KaskoPaketi kasko = (KaskoPaketi)cmbKasko.SelectedItem;
            if (musteri == null || arac == null || paket == null || kasko == null) return;

            lblMusteriBilgi.Text = musteri.IndirimAciklamasi;
            lblKampanya.Text = sistem.Kiralamalar.KampanyaBilgisi(arac);
            lblPaketAciklama.Text = paket.Aciklama;
            lblKaskoAciklama.Text = kasko.Aciklama + "\n" + kasko.HasarKurali;

            FiyatDetayi fiyat = sistem.Kiralamalar.FiyatTeklifiAl(musteri, arac, paket, kasko, (int)nudGun.Value, (int)nudKm.Value);
            lblKira.Text = fiyat.KiraBedeli.ToString("C2");
            lblKampanyaTutar.Text = "- " + fiyat.KampanyaIndirimi.ToString("C2");
            lblMusteriIndirimi.Text = "- " + fiyat.MusteriIndirimi.ToString("C2");
            lblKmAsim.Text = fiyat.KmAsimBedeli.ToString("C2");
            lblKasko.Text = fiyat.KaskoBedeli.ToString("C2");
            lblKdv.Text = fiyat.Kdv.ToString("C2");
            lblToplam.Text = fiyat.GenelToplam.ToString("C2");
            TutarlariHizala();
        }

        // Farklı ekran ölçeklerinde (DPI) tutarlar kutunun dışına taşmasın diye
        // sağdaki tutar etiketleri kutunun o anki genişliğine göre yerleştirilir.
        private void TutarlariHizala()
        {
            int bosluk = lblKiraBaslik.Left;
            int orta = grpFiyat.ClientSize.Width / 2;
            int sagKenar = grpFiyat.ClientSize.Width - bosluk;

            Label[] tutarlar = { lblKira, lblKampanyaTutar, lblMusteriIndirimi, lblKmAsim, lblKasko, lblKdv };
            foreach (Label etiket in tutarlar)
            {
                etiket.Left = orta;
                etiket.Width = sagKenar - orta;
            }
            lblToplam.Left = lblToplamBaslik.Right;
            lblToplam.Width = sagKenar - lblToplam.Left;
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
