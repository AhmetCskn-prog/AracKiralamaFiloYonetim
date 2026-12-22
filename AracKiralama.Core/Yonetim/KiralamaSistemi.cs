using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Yonetim
{
    // Yönetici sınıfları bir arada tutar. Formlar bu nesne üzerinden işlem yapar.
    public class KiralamaSistemi
    {
        private readonly FiloYoneticisi filo = new FiloYoneticisi();
        private readonly MusteriYoneticisi musteriler = new MusteriYoneticisi();
        private readonly KiralamaYoneticisi kiralamalar = new KiralamaYoneticisi();
        private readonly RaporOlusturucu raporlar = new RaporOlusturucu();

        public string FirmaAdi { get { return "CY Oto Kiralama"; } }
        public FiloYoneticisi Filo { get { return filo; } }
        public MusteriYoneticisi Musteriler { get { return musteriler; } }
        public KiralamaYoneticisi Kiralamalar { get { return kiralamalar; } }
        public RaporOlusturucu Raporlar { get { return raporlar; } }

        // Açık kiralaması olan müşteri silinemez. Kontrol iki yöneticiyi de
        // ilgilendirdiği için bu sınıfta yapılıyor.
        public void MusteriSil(Musteri musteri)
        {
            if (musteri == null)
                throw new ArgumentException("Müşteri seçilmelidir.");
            if (kiralamalar.AcikKiralamasiVarMi(musteri))
                throw new InvalidOperationException("Açık kiralaması olan müşteri silinemez.");
            musteriler.MusteriSil(musteri);
        }

        // Program açıldığında denemek için hazır kayıtlar (kişi ve firmalar hayalidir)
        public void OrnekVeriYukle()
        {
            Arac transit = new Kamyonet("16 FRD 789", "Ford", "Transit", 2021, 2400m, 88000, 1200);
            Arac zoe = new ElektrikliArac("41 ELK 220", "Renault", "Zoe", 2021, 1800m, 31000, 395);

            filo.AracEkle(new Otomobil("34 ABC 123", "Renault", "Clio", 2022, 1500m, 42000, 391));
            filo.AracEkle(new Otomobil("06 KLM 456", "Skoda", "Superb", 2023, 2800m, 25500, 625));
            filo.AracEkle(transit);
            filo.AracEkle(new Kamyonet("35 FTC 321", "Fiat", "Doblo Cargo", 2020, 1900m, 96500, 750));
            filo.AracEkle(new Motosiklet("07 MTR 54", "Honda", "PCX", 2023, 700m, 8200, 125));
            filo.AracEkle(new Motosiklet("34 YMH 700", "Yamaha", "MT-07", 2022, 1300m, 14000, 689));
            filo.AracEkle(new ElektrikliArac("34 TGG 101", "Togg", "T10X", 2024, 3200m, 12000, 523));
            filo.AracEkle(zoe);

            Musteri bir = new BireyselMusteri("10000000001", "Deneme Müşteri Bir", "05000000001", DateTime.Today.AddYears(-8));
            Musteri firma = new KurumsalMusteri("1000000001", "Deneme Lojistik A.Ş.", "Deneme Yetkili", "05000000004", DateTime.Today.AddYears(-12));
            musteriler.MusteriEkle(bir);
            musteriler.MusteriEkle(new BireyselMusteri("10000000002", "Deneme Müşteri İki", "05000000002", DateTime.Today.AddYears(-2)));
            musteriler.MusteriEkle(new BireyselMusteri("10000000003", "Deneme Müşteri Üç", "05000000003", DateTime.Today.AddMonths(-6)));
            musteriler.MusteriEkle(firma);

            // Biri bitmiş ve ödenmiş, biri devam eden iki örnek kiralama
            Kiralama biten = kiralamalar.KiralamaBaslat(bir, zoe, kiralamalar.Paketler[0], kiralamalar.Kaskolar[1], 3, 600);
            kiralamalar.AracTeslimAl(biten, 31640, 0, 0);
            biten.OdemeYap();
            kiralamalar.KiralamaBaslat(firma, transit, kiralamalar.Paketler[2], kiralamalar.Kaskolar[2], 5, 1200);
        }
    }
}
