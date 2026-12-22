using AracKiralama.Core.Modeller;
using AracKiralama.Core.Paketler;

namespace AracKiralama.Core.Yonetim
{
    public class KiralamaYoneticisi
    {
        private readonly List<Kiralama> kiralamalar = new List<Kiralama>();
        private readonly KiraHesaplamaMotoru motor = new KiraHesaplamaMotoru();
        private int siradakiNo = 1;

        private readonly List<KiralamaPaketi> paketler = new List<KiralamaPaketi>
        {
            new StandartPaket(),
            new EkonomikPaket(),
            new SinirsizKmPaketi()
        };

        private readonly List<KaskoPaketi> kaskolar = new List<KaskoPaketi>
        {
            new TemelKasko(),
            new GenisKasko(),
            new TamKasko()
        };

        public List<KiralamaPaketi> Paketler
        {
            get { return new List<KiralamaPaketi>(paketler); }
        }

        public List<KaskoPaketi> Kaskolar
        {
            get { return new List<KaskoPaketi>(kaskolar); }
        }

        public List<Kiralama> TumKiralamalar()
        {
            return new List<Kiralama>(kiralamalar);
        }

        // Açık: ödemesi henüz alınmamış kiralamalar
        public List<Kiralama> Listele(bool sadeceAciklar)
        {
            if (!sadeceAciklar)
                return TumKiralamalar();
            return kiralamalar.Where(k => k.AcikMi).ToList();
        }

        // Kiralama başlamadan önce tahmini tutarı gösterir (gecikme ve hasar yok sayılır).
        public FiyatDetayi FiyatTeklifiAl(Musteri musteri, Arac arac, KiralamaPaketi paket, KaskoPaketi kasko, int gun, int tahminiKm)
        {
            return motor.Hesapla(musteri, arac, paket, kasko, gun, tahminiKm, 0, 0);
        }

        public string KampanyaBilgisi(Arac arac)
        {
            return motor.KampanyaBilgisi(arac);
        }

        public Kiralama KiralamaBaslat(Musteri musteri, Arac arac, KiralamaPaketi paket, KaskoPaketi kasko, int gun, int tahminiKm)
        {
            FiyatDetayi teklif = FiyatTeklifiAl(musteri, arac, paket, kasko, gun, tahminiKm);

            if (musteri.EhliyetYili < arac.MinimumEhliyetYili)
                throw new InvalidOperationException(arac.TurAdi + " kiralamak için en az " + arac.MinimumEhliyetYili + " yıllık ehliyet gereklidir.");

            Kiralama kiralama = new Kiralama(siradakiNo, musteri, arac, paket, kasko, gun, teklif);
            arac.KirayaVer();
            kiralamalar.Add(kiralama);
            siradakiNo++;
            return kiralama;
        }

        public void AracTeslimAl(Kiralama kiralama, int donusKm, int gecikmeGunu, decimal hasarTutari)
        {
            if (kiralama == null)
                throw new ArgumentException("Kiralama seçilmelidir.");
            if (kiralama.Durum != KiralamaDurumu.Aktif)
                throw new InvalidOperationException("Bu kiralama devam etmiyor, araç teslim alınamaz.");

            int gidilenKm = donusKm - kiralama.Arac.Kilometre;
            if (gidilenKm < 0)
                throw new ArgumentException("Dönüş kilometresi, aracın çıkış kilometresinden (" + kiralama.Arac.Kilometre + ") küçük olamaz.");

            FiyatDetayi sonFiyat = motor.Hesapla(kiralama.Musteri, kiralama.Arac, kiralama.Paket, kiralama.Kasko,
                kiralama.GunSayisi, gidilenKm, gecikmeGunu, hasarTutari);
            kiralama.TeslimEt(gidilenKm, gecikmeGunu, hasarTutari, sonFiyat);

            // Sadakat indirimi için tamamlanan kiralama sayısı artırılıyor.
            kiralama.Musteri.KiralamaTamamlandi();
        }

        public void KiralamaIptalEt(Kiralama kiralama)
        {
            if (kiralama == null)
                throw new ArgumentException("Kiralama seçilmelidir.");
            kiralama.IptalEt();
        }

        public bool AcikKiralamasiVarMi(Musteri musteri)
        {
            return kiralamalar.Any(k => k.Musteri == musteri && k.AcikMi);
        }

        public decimal ToplamGelir()
        {
            return kiralamalar.Where(k => k.OdendiMi).Sum(k => k.OdenecekTutar);
        }

        // Ödemesi alınan kiralamaların araç türüne göre gelir toplamı
        public Dictionary<string, decimal> TureGoreGelir()
        {
            Dictionary<string, decimal> gelirler = new Dictionary<string, decimal>();
            foreach (Kiralama kiralama in kiralamalar)
            {
                if (!kiralama.OdendiMi)
                    continue;

                string tur = kiralama.Arac.TurAdi;
                if (!gelirler.ContainsKey(tur))
                    gelirler.Add(tur, 0);
                gelirler[tur] += kiralama.OdenecekTutar;
            }
            return gelirler;
        }
    }
}
