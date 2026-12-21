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

            ApplicationConfiguration.Initialize();

            KiralamaSistemi sistem = new KiralamaSistemi();
            sistem.OrnekVeriYukle();
            Application.Run(new AnaForm(sistem));
        }
    }
}
