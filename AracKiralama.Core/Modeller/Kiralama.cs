using AracKiralama.Core.Arayuzler;
using AracKiralama.Core.Paketler;

namespace AracKiralama.Core.Modeller
{
    public class Kiralama : IOdenebilir, IRaporlanabilir
    {
        public const int EnFazlaGun = 365;

        private readonly int kiralamaNo;
        private readonly Musteri musteri;
        private readonly Arac arac;
        private readonly KiralamaPaketi paket;
        private readonly KaskoPaketi kasko;
        private readonly DateTime baslangicTarihi;
        private int gunSayisi;
        private int gidilenKm;
        private int gecikmeGunu;
        private decimal hasarTutari;
        private FiyatDetayi fiyat;
        private KiralamaDurumu durum;

        // internal: kiralama sadece KiralamaYoneticisi.KiralamaBaslat() ile açılabilir.
        internal Kiralama(int kiralamaNo, Musteri musteri, Arac arac, KiralamaPaketi paket, KaskoPaketi kasko, int gunSayisi, FiyatDetayi fiyat)
        {
            this.kiralamaNo = kiralamaNo;
            this.musteri = musteri ?? throw new ArgumentException("Müşteri seçilmelidir.");
            this.arac = arac ?? throw new ArgumentException("Araç seçilmelidir.");
            this.paket = paket ?? throw new ArgumentException("Kiralama paketi seçilmelidir.");
            this.kasko = kasko ?? throw new ArgumentException("Kasko paketi seçilmelidir.");
            this.fiyat = fiyat ?? throw new ArgumentException("Fiyat bilgisi eksik.");
            GunSayisi = gunSayisi;
            baslangicTarihi = DateTime.Today;
            durum = KiralamaDurumu.Aktif;
        }

        public int KiralamaNo { get { return kiralamaNo; } }
        public Musteri Musteri { get { return musteri; } }
        public Arac Arac { get { return arac; } }
        public KiralamaPaketi Paket { get { return paket; } }
        public KaskoPaketi Kasko { get { return kasko; } }
        public DateTime BaslangicTarihi { get { return baslangicTarihi; } }
        public DateTime PlanlananTeslimTarihi { get { return baslangicTarihi.AddDays(gunSayisi); } }
        public FiyatDetayi Fiyat { get { return fiyat; } }
        public KiralamaDurumu Durum { get { return durum; } }

        public int GunSayisi
        {
            get { return gunSayisi; }
            private set
            {
                if (value < 1 || value > EnFazlaGun)
                    throw new ArgumentException("Gün sayısı 1 ile " + EnFazlaGun + " arasında olmalıdır.");
                gunSayisi = value;
            }
        }

        public int GidilenKm
        {
            get { return gidilenKm; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Gidilen kilometre negatif olamaz.");
                gidilenKm = value;
            }
        }

        public int GecikmeGunu
        {
            get { return gecikmeGunu; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Gecikme günü negatif olamaz.");
                gecikmeGunu = value;
            }
        }

        public decimal HasarTutari
        {
            get { return hasarTutari; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Hasar tutarı negatif olamaz.");
                hasarTutari = value;
            }
        }

        // Tabloda gösterim için kullanılan özellikler
        public string MusteriAdi { get { return musteri.GorunenAd; } }
        public string AracPlaka { get { return arac.Plaka; } }
        public string AracBilgisi { get { return arac.ToString(); } }
        public string PaketAdi { get { return paket.Ad; } }
        public string KaskoAdi { get { return kasko.Ad; } }

        public string DurumMetni
        {
            get
            {
                if (durum == KiralamaDurumu.Aktif) return "Devam ediyor";
                if (durum == KiralamaDurumu.TeslimAlindi) return "Ödeme bekliyor";
                if (durum == KiralamaDurumu.Iptal) return "İptal edildi";
                return "Ödendi";
            }
        }

        // Devam eden veya ödemesi bekleyen kiralama "açık" sayılır.
        public bool AcikMi
        {
            get { return DevamEdiyorMu || OdemeBekliyorMu; }
        }

        // Araç henüz teslim alınmadı: teslim alma ve iptal sadece bu durumda yapılabilir.
        public bool DevamEdiyorMu
        {
            get { return durum == KiralamaDurumu.Aktif; }
        }

        // Araç teslim alındı ama ödeme alınmadı.
        public bool OdemeBekliyorMu
        {
            get { return durum == KiralamaDurumu.TeslimAlindi; }
        }

        // IOdenebilir (iptal edilen kiralamada ödenecek tutar yoktur)
        public decimal OdenecekTutar
        {
            get
            {
                if (durum == KiralamaDurumu.Iptal)
                    return 0;
                return fiyat.GenelToplam;
            }
        }

        public bool OdendiMi { get { return durum == KiralamaDurumu.Odendi; } }

        public void OdemeYap()
        {
            if (durum == KiralamaDurumu.Iptal)
                throw new InvalidOperationException("İptal edilen kiralamanın ödemesi alınamaz.");
            if (durum == KiralamaDurumu.Aktif)
                throw new InvalidOperationException("Araç teslim alınmadan ödeme yapılamaz.");
            if (OdendiMi)
                throw new InvalidOperationException("Bu kiralamanın ödemesi zaten alınmış.");
            durum = KiralamaDurumu.Odendi;
        }

        // Araç geri geldiğinde gerçek km, gecikme ve hasara göre son fiyat kaydedilir.
        internal void TeslimEt(int gidilenKm, int gecikmeGunu, decimal hasarTutari, FiyatDetayi sonFiyat)
        {
            if (durum != KiralamaDurumu.Aktif)
                throw new InvalidOperationException("Bu kiralama devam etmiyor, araç teslim alınamaz.");
            if (sonFiyat == null)
                throw new ArgumentException("Fiyat bilgisi eksik.");

            GidilenKm = gidilenKm;
            GecikmeGunu = gecikmeGunu;
            HasarTutari = hasarTutari;
            arac.TeslimAl(gidilenKm);
            fiyat = sonFiyat;
            durum = KiralamaDurumu.TeslimAlindi;
        }

        // Yanlış açılan kiralama, araç teslim alınmadan iptal edilebilir.
        internal void IptalEt()
        {
            if (durum != KiralamaDurumu.Aktif)
                throw new InvalidOperationException("Sadece devam eden kiralamalar iptal edilebilir.");
            arac.KiralamaIptalEdildi();
            durum = KiralamaDurumu.Iptal;
        }

        public string RaporSatiriOlustur()
        {
            return $"#{kiralamaNo,-5} {baslangicTarihi:dd.MM.yyyy}  {musteri.GorunenAd,-40} {arac.Plaka,-12} {gunSayisi,3} gün  {OdenecekTutar,12:N2} TL   {DurumMetni}";
        }
    }
}
