using AracKiralama.Core.Arayuzler;

namespace AracKiralama.Core.Modeller
{
    public class Musteri : IRaporlanabilir
    {
        private string tcNo;
        private string adSoyad;
        private string telefon;
        private DateTime ehliyetTarihi;

        public Musteri(string tcNo, string adSoyad, string telefon, DateTime ehliyetTarihi)
        {
            TcNo = tcNo;
            AdSoyad = adSoyad;
            Telefon = telefon;
            EhliyetTarihi = ehliyetTarihi;
        }

        public string TcNo
        {
            get { return tcNo; }
            private set
            {
                string temiz = (value ?? "").Trim();
                if (temiz.Length != 11 || !SadeceRakamMi(temiz) || temiz[0] == '0')
                    throw new ArgumentException("T.C. kimlik numarası 11 haneli olmalı ve 0 ile başlamamalıdır.");
                tcNo = temiz;
            }
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("Ad soyad en az 3 karakter olmalıdır.");
                adSoyad = value.Trim();
            }
        }

        public string Telefon
        {
            get { return telefon; }
            private set
            {
                string temiz = (value ?? "").Replace(" ", "");
                if (temiz.Length != 11 || !SadeceRakamMi(temiz) || !temiz.StartsWith("05"))
                    throw new ArgumentException("Telefon 05XXXXXXXXX biçiminde 11 haneli olmalıdır.");
                telefon = temiz;
            }
        }

        public DateTime EhliyetTarihi
        {
            get { return ehliyetTarihi; }
            private set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("Ehliyet tarihi ileri bir tarih olamaz.");
                ehliyetTarihi = value.Date;
            }
        }

        // Ehliyetin kaç tam yıldır kullanıldığını verir.
        public int EhliyetYili
        {
            get
            {
                int yil = DateTime.Today.Year - ehliyetTarihi.Year;
                if (ehliyetTarihi.AddYears(yil) > DateTime.Today)
                    yil--;
                return yil;
            }
        }

        public string RaporSatiriOlustur()
        {
            return $"{tcNo,-13} {adSoyad,-26} {telefon,-13} Ehliyet: {EhliyetYili} yıl";
        }

        public override string ToString()
        {
            return adSoyad + " (" + tcNo + ")";
        }

        private static bool SadeceRakamMi(string metin)
        {
            foreach (char karakter in metin)
            {
                if (karakter < '0' || karakter > '9')
                    return false;
            }
            return true;
        }
    }
}
