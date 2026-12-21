using AracKiralama.Core.Modeller;
using AracKiralama.Core.Olusturucular;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class AracEkleForm : Form
    {
        private readonly FiloYoneticisi filo;

        public AracEkleForm(FiloYoneticisi filo)
        {
            InitializeComponent();
            this.filo = filo;
            cmbTur.DataSource = filo.AracTurleri;
        }

        // Tür değişince özel alanın etiketi seçilen nesneden gelir, burada tür kontrolü yok.
        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            AracOlusturucu tur = (AracOlusturucu)cmbTur.SelectedItem;
            lblOzel.Text = tur.OzelAlanEtiketi;
            nudOzel.Value = tur.VarsayilanDeger;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (!AlanlarDoluMu()) return;
            try
            {
                AracOlusturucu tur = (AracOlusturucu)cmbTur.SelectedItem;
                Arac arac = tur.Olustur(txtPlaka.Text, txtMarka.Text, txtModel.Text, (int)nudYil.Value,
                    nudUcret.Value, (int)nudKm.Value, (int)nudOzel.Value);
                filo.AracEkle(arac);
                Mesaj.Bilgi(arac + " filoya eklendi.");
                Close();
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
            foreach (TextBox kutu in new List<TextBox> { txtPlaka, txtMarka, txtModel })
            {
                if (string.IsNullOrWhiteSpace(kutu.Text))
                {
                    hataGosterici.SetError(kutu, "Bu alan boş bırakılamaz.");
                    tamam = false;
                }
            }
            return tamam;
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
