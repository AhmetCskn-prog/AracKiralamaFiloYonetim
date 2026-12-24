using AracKiralama.Core.Modeller;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class TeslimForm : Form
    {
        private readonly KiralamaYoneticisi kiralamalar;
        private readonly Kiralama kiralama;

        public TeslimForm(KiralamaYoneticisi kiralamalar, Kiralama kiralama)
        {
            InitializeComponent();
            this.kiralamalar = kiralamalar;
            this.kiralama = kiralama;

            lblArac.Text = kiralama.AracBilgisi;
            lblCikisKm.Text = "Çıkış kilometresi: " + kiralama.Arac.Kilometre.ToString("N0");
            lblKasko.Text = kiralama.KaskoAdi + ": " + kiralama.Kasko.HasarKurali;
            // Kilometre her teslimde arttığı için üst sınır aracın o anki kilometresine göre verilir.
            nudDonusKm.Maximum = kiralama.Arac.Kilometre + 1000000;
            nudDonusKm.Value = kiralama.Arac.Kilometre;
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            try
            {
                kiralamalar.AracTeslimAl(kiralama, (int)nudDonusKm.Value, (int)nudGecikme.Value, nudHasar.Value);
                Mesaj.Bilgi("Araç teslim alındı."
                    + "\nKm aşım: " + kiralama.Fiyat.KmAsimBedeli.ToString("C2")
                    + "\nGecikme: " + kiralama.Fiyat.GecikmeBedeli.ToString("C2")
                    + "\nMüşterinin hasar payı: " + kiralama.Fiyat.HasarBedeli.ToString("C2")
                    + "\n\nÖdenecek tutar: " + kiralama.OdenecekTutar.ToString("C2"));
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
