using System.Text;
using AracKiralama.Core.Arayuzler;

namespace AracKiralama.Core.Yonetim
{
    public class RaporOlusturucu
    {
        // Araç, müşteri ve kiralama listeleri aynı metotla raporlanır.
        public string ListeRaporu(string baslik, IEnumerable<IRaporlanabilir> kayitlar)
        {
            StringBuilder rapor = BaslikYaz(baslik);
            int adet = 0;

            foreach (IRaporlanabilir kayit in kayitlar)
            {
                rapor.AppendLine(kayit.RaporSatiriOlustur());
                adet++;
            }

            rapor.AppendLine();
            rapor.AppendLine("Toplam kayıt: " + adet);
            return rapor.ToString();
        }

        public string GelirRaporu(Dictionary<string, decimal> gelirler)
        {
            StringBuilder rapor = BaslikYaz("GELİR RAPORU (ödemesi alınan kiralamalar)");

            foreach (KeyValuePair<string, decimal> gelir in gelirler)
                rapor.AppendLine($"{gelir.Key,-18} {gelir.Value,14:N2} TL");

            rapor.AppendLine();
            rapor.AppendLine($"{"Toplam",-18} {gelirler.Values.Sum(),14:N2} TL");
            return rapor.ToString();
        }

        public void DosyayaKaydet(string dosyaYolu, string rapor)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
                throw new ArgumentException("Dosya adı boş olamaz.");
            if (string.IsNullOrWhiteSpace(rapor))
                throw new ArgumentException("Kaydedilecek rapor boş.");
            File.WriteAllText(dosyaYolu, rapor, Encoding.UTF8);
        }

        private static StringBuilder BaslikYaz(string baslik)
        {
            StringBuilder rapor = new StringBuilder();
            rapor.AppendLine(baslik);
            rapor.AppendLine("Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            rapor.AppendLine(new string('-', 100));
            return rapor;
        }
    }
}
