using System.Globalization;
using AracKiralama.Core.Yonetim;

namespace AracKiralama.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Para ve tarih biçimleri her bilgisayarda Türkçe görünsün.
            CultureInfo kultur = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = kultur;
            CultureInfo.CurrentCulture = kultur;

            // Formlarda yakalanmayan bir hata olursa program kapanmasın, mesaj gösterilsin.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += BeklenmeyenHata;

            ApplicationConfiguration.Initialize();

            KiralamaSistemi sistem = new KiralamaSistemi();
            sistem.OrnekVeriYukle();
            Application.Run(new AnaForm(sistem));
        }

        private static void BeklenmeyenHata(object sender, ThreadExceptionEventArgs e)
        {
            Mesaj.Hata("Beklenmeyen bir hata oluştu:\n" + e.Exception.Message);
        }
    }
}
