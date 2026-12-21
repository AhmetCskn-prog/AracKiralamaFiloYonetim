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

        public FiloYoneticisi Filo { get { return filo; } }
        public MusteriYoneticisi Musteriler { get { return musteriler; } }
        public KiralamaYoneticisi Kiralamalar { get { return kiralamalar; } }
        public RaporOlusturucu Raporlar { get { return raporlar; } }

        // Program açıldığında denemek için hazır kayıtlar (kişiler hayalidir)
        public void OrnekVeriYukle()
        {
            filo.AracEkle(new Otomobil("34 ABC 123", "Renault", "Clio", 2022, 1500m, 42000, 391));
            filo.AracEkle(new Otomobil("06 KLM 456", "Skoda", "Superb", 2023, 2800m, 25500, 625));
            filo.AracEkle(new Kamyonet("16 FRD 789", "Ford", "Transit", 2021, 2400m, 88000, 1200));
            filo.AracEkle(new Kamyonet("35 FTC 321", "Fiat", "Doblo Cargo", 2020, 1900m, 96500, 750));
            filo.AracEkle(new Motosiklet("07 MTR 54", "Honda", "PCX", 2023, 700m, 8200, 125));
            filo.AracEkle(new Motosiklet("34 YMH 700", "Yamaha", "MT-07", 2022, 1300m, 14000, 689));
            filo.AracEkle(new ElektrikliArac("34 TGG 101", "Togg", "T10X", 2024, 3200m, 12000, 523));
            filo.AracEkle(new ElektrikliArac("41 ELK 220", "Renault", "Zoe", 2021, 1800m, 31000, 395));

            musteriler.MusteriEkle(new Musteri("10000000001", "Deneme Müşteri Bir", "05000000001", DateTime.Today.AddYears(-8)));
            musteriler.MusteriEkle(new Musteri("10000000002", "Deneme Müşteri İki", "05000000002", DateTime.Today.AddYears(-2)));
            musteriler.MusteriEkle(new Musteri("10000000003", "Deneme Müşteri Üç", "05000000003", DateTime.Today.AddMonths(-6)));
        }
    }
}
