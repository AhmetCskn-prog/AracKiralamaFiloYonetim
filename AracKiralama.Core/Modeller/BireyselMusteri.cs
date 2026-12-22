namespace AracKiralama.Core.Modeller
{
    public class BireyselMusteri : Musteri
    {
        private const int SadakatSiniri = 3;
        private string tcNo;

        public BireyselMusteri(string tcNo, string adSoyad, string telefon, DateTime ehliyetTarihi)
            : base(adSoyad, telefon, ehliyetTarihi)
        {
            TcNo = tcNo;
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

        public override string KimlikNo { get { return tcNo; } }
        public override string MusteriTuru { get { return "Bireysel"; } }

        public override string IndirimAciklamasi
        {
            get
            {
                if (TamamlananKiralama >= SadakatSiniri)
                    return "Sadık müşteri: %10 indirim";
                return "Sadakat indirimine " + (SadakatSiniri - TamamlananKiralama) + " kiralama kaldı";
            }
        }

        // 3 kiralamasını tamamlamış bireysel müşteriye %10 sadakat indirimi
        public override decimal IndirimHesapla(decimal kiraBedeli)
        {
            if (TamamlananKiralama >= SadakatSiniri)
                return kiraBedeli * 0.10m;
            return 0;
        }
    }
}
