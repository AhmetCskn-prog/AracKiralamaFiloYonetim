using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    public partial class AnaForm : Form
    {
        // Hangi menü butonunun hangi sayfayı açacağı burada eşleştiriliyor.
        private readonly Dictionary<Button, UserControl> sayfalar = new Dictionary<Button, UserControl>();

        public AnaForm(KiralamaSistemi sistem)
        {
            InitializeComponent();
            // Pencere sayfalardan küçük olursa içerik kesilmesin, kaydırma çubuğu çıksın.
            // Boyut ekran ölçeğine (DPI) göre büyütülmüş hâliyle alındığı için her ekranda doğru çalışır.
            pnlIcerik.AutoScrollMinSize = pnlIcerik.Size;
            pnlIcerik.AutoScroll = true;
            // Pencere sayfaların sığdığı boyuttan küçültülemesin ama ekrandan da büyük olmasın.
            // Ekran ölçeği büyükse pencere ekrana sığmayabilir, o zaman tam ekran açılır.
            Rectangle ekran = Screen.PrimaryScreen.WorkingArea;
            MinimumSize = new Size(Math.Min(Width, ekran.Width), Math.Min(Height, ekran.Height));
            if (Width > ekran.Width || Height > ekran.Height)
                WindowState = FormWindowState.Maximized;
            lblLogo.Text = sistem.FirmaAdi;
            lblTarih.Text = DateTime.Today.ToString("dd MMMM yyyy");

            sayfalar.Add(btnFilo, new FiloSayfasi(sistem));
            sayfalar.Add(btnMusteriler, new MusteriSayfasi(sistem));
            sayfalar.Add(btnKiralamalar, new KiralamaSayfasi(sistem));
            sayfalar.Add(btnRaporlar, new RaporSayfasi(sistem));

            foreach (UserControl sayfa in sayfalar.Values)
            {
                sayfa.Dock = DockStyle.Fill;
                sayfa.Visible = false;
                pnlIcerik.Controls.Add(sayfa);
            }

            SayfaAc(btnFilo);
        }

        // Dört menü butonu da bu olayı kullanıyor.
        private void MenuButonu_Click(object sender, EventArgs e)
        {
            SayfaAc((Button)sender);
        }

        private void SayfaAc(Button secilenButon)
        {
            foreach (KeyValuePair<Button, UserControl> kayit in sayfalar)
            {
                kayit.Key.BackColor = Tema.MenuArkaPlan;
                kayit.Value.Visible = false;
            }

            secilenButon.BackColor = Tema.MenuSecili;
            UserControl sayfa = sayfalar[secilenButon];
            sayfa.Visible = true;
            ((ISayfa)sayfa).Yenile();
        }
    }
}
