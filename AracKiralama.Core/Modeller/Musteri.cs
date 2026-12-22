using AracKiralama.Core.Arayuzler;

namespace AracKiralama.Core.Modeller
{
    // Bireysel ve kurumsal müşterilerin ortak sınıfı.
    // İndirim kuralı müşteri türüne göre değiştiği için abstract bırakıldı.
    public abstract class Musteri : IRaporlanabilir
    {
        private string adSoyad;
        private string telefon;
        private DateTime ehliyetTarihi;
        private int tamamlananKiralama;

        protected Musteri(string adSoyad, string telefon, DateTime ehliyetTarihi)
        {
            AdSoyad = adSoyad;
            Telefon = telefon;
            EhliyetTarihi = ehliyetTarihi;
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

        public int TamamlananKiralama
        {
            get { return tamamlananKiralama; }
        }

        public abstract string KimlikNo { get; }
        public abstract string MusteriTuru { get; }
        public abstract string IndirimAciklamasi { get; }

        // Kampanya düşüldükten sonra kalan kira bedeli üzerinden indirim tutarını verir.
        public abstract decimal IndirimHesapla(decimal kiraBedeli);

        // Listelerde görünen ad. Kurumsal müşteride firma adı da eklenir.
        public virtual string GorunenAd
        {
            get { return adSoyad; }
        }

        // internal: sadece Core projesi içinden çağrılabilir, formlar bu sayıyı değiştiremez.
        internal void KiralamaTamamlandi()
        {
            tamamlananKiralama++;
        }

        public string RaporSatiriOlustur()
        {
            return $"{MusteriTuru,-10} {KimlikNo,-13} {GorunenAd,-40} {telefon,-13} {tamamlananKiralama,3} kiralama   {IndirimAciklamasi}";
        }

        public override string ToString()
        {
            return GorunenAd + " (" + KimlikNo + ")";
        }

        protected static bool SadeceRakamMi(string metin)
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
