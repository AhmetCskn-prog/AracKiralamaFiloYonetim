using System.Text.RegularExpressions;
using AracKiralama.Core.Arayuzler;

namespace AracKiralama.Core.Modeller
{
    // Bütün araç türlerinin ortak özelliklerini tutan temel sınıf.
    // Kira bedeli her araçta farklı hesaplandığı için ilgili metot abstract.
    public abstract class Arac : IRaporlanabilir
    {
        private string plaka;
        private string marka;
        private string model;
        private int yil;
        private decimal gunlukUcret;
        private int kilometre;
        private int sonBakimKilometresi;
        private AracDurumu durum;

        protected Arac(string plaka, string marka, string model, int yil, decimal gunlukUcret, int kilometre)
        {
            Plaka = plaka;
            Marka = marka;
            Model = model;
            Yil = yil;
            GunlukUcret = gunlukUcret;
            Kilometre = kilometre;

            // Araç filoya bakımı yapılmış olarak giriyor kabul ediyoruz.
            sonBakimKilometresi = kilometre;
            durum = AracDurumu.Musait;
        }

        public string Plaka
        {
            get { return plaka; }
            private set { plaka = PlakaDuzenle(value); }
        }

        public string Marka
        {
            get { return marka; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş bırakılamaz.");
                marka = value.Trim();
            }
        }

        public string Model
        {
            get { return model; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model boş bırakılamaz.");
                model = value.Trim();
            }
        }

        public int Yil
        {
            get { return yil; }
            private set
            {
                if (value < 1990 || value > DateTime.Today.Year + 1)
                    throw new ArgumentException("Model yılı 1990 ile " + (DateTime.Today.Year + 1) + " arasında olmalıdır.");
                yil = value;
            }
        }

        public decimal GunlukUcret
        {
            get { return gunlukUcret; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Günlük ücret sıfırdan büyük olmalıdır.");
                gunlukUcret = value;
            }
        }

        public int Kilometre
        {
            get { return kilometre; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Kilometre negatif olamaz.");
                if (value < kilometre)
                    throw new ArgumentException("Aracın kilometresi düşürülemez.");
                kilometre = value;
            }
        }

        public AracDurumu Durum
        {
            get { return durum; }
        }

        public string DurumMetni
        {
            get
            {
                if (durum == AracDurumu.Kirada) return "Kirada";
                if (durum == AracDurumu.Bakimda) return "Bakımda";
                return BakimGerekliMi ? "Müsait (bakım zamanı)" : "Müsait";
            }
        }

        public bool BakimGerekliMi
        {
            get { return kilometre - sonBakimKilometresi >= BakimAraligiKm; }
        }

        // Bir sonraki bakıma kaç km kaldığı (bakım zamanı geçtiyse 0)
        public int BakimaKalanKm
        {
            get { return Math.Max(0, BakimAraligiKm - (kilometre - sonBakimKilometresi)); }
        }

        // Türetilen sınıfların doldurmak zorunda olduğu üyeler
        public abstract string TurAdi { get; }
        public abstract string OzellikBilgisi { get; }
        public abstract int GunlukKmLimiti { get; }
        public abstract decimal KmAsimUcreti { get; }
        public abstract decimal RiskKatsayisi { get; }
        public abstract int BakimAraligiKm { get; }

        public abstract decimal KiraBedeliHesapla(int gun);

        // Gerekirse türetilen sınıflarda değiştirilebilen kurallar
        public virtual int MinimumEhliyetYili
        {
            get { return 1; }
        }

        public virtual decimal KmAsimBedeliHesapla(int gidilenKm, int kmLimiti)
        {
            if (gidilenKm <= kmLimiti)
                return 0;
            return (gidilenKm - kmLimiti) * KmAsimUcreti;
        }

        public virtual decimal GecikmeBedeliHesapla(int gecikmeGunu)
        {
            return gecikmeGunu * GunlukUcret * 1.5m;
        }

        // internal: araç sadece Core içindeki KiralamaYoneticisi üzerinden kiraya verilip
        // teslim alınabilir. Böylece formlar kiralama açmadan bir aracı "kirada" yapamaz.
        internal void KirayaVer()
        {
            if (durum != AracDurumu.Musait)
                throw new InvalidOperationException(plaka + " plakalı araç şu anda müsait değil.");
            durum = AracDurumu.Kirada;
        }

        internal void TeslimAl(int gidilenKm)
        {
            if (durum != AracDurumu.Kirada)
                throw new InvalidOperationException(plaka + " plakalı araç kirada değil.");
            if (gidilenKm < 0)
                throw new ArgumentException("Gidilen kilometre negatif olamaz.");

            Kilometre = kilometre + gidilenKm;
            durum = AracDurumu.Musait;
        }

        // Kiralama iptal edilince araç, kilometresi değişmeden tekrar müsait olur.
        internal void KiralamaIptalEdildi()
        {
            if (durum != AracDurumu.Kirada)
                throw new InvalidOperationException(plaka + " plakalı araç kirada değil.");
            durum = AracDurumu.Musait;
        }

        public void BakimaAl()
        {
            if (durum != AracDurumu.Musait)
                throw new InvalidOperationException("Sadece müsait araçlar bakıma alınabilir.");
            durum = AracDurumu.Bakimda;
        }

        public void BakimdanCikar()
        {
            if (durum != AracDurumu.Bakimda)
                throw new InvalidOperationException("Bu araç bakımda değil.");
            sonBakimKilometresi = kilometre;
            durum = AracDurumu.Musait;
        }

        public string RaporSatiriOlustur()
        {
            return $"{plaka,-12} {TurAdi,-16} {marka + " " + model,-24} {yil,-6} {kilometre,9:N0} km   {gunlukUcret,10:N2} TL   {DurumMetni}";
        }

        public override string ToString()
        {
            return $"{plaka} - {marka} {model} ({TurAdi})";
        }

        // "34abc123" gibi girişleri "34 ABC 123" haline getirir.
        // static olduğu için filo içinde plaka ile arama yaparken de kullanılıyor.
        public static string PlakaDuzenle(string deger)
        {
            string temiz = (deger ?? "").Replace(" ", "").ToUpperInvariant();
            Match sonuc = Regex.Match(temiz, "^(0[1-9]|[1-7][0-9]|8[01])([A-Z]{1,3})([0-9]{2,5})$");

            if (!sonuc.Success)
                throw new ArgumentException("Plaka geçersiz. Örnek: 34 ABC 123");

            return sonuc.Groups[1].Value + " " + sonuc.Groups[2].Value + " " + sonuc.Groups[3].Value;
        }
    }
}
