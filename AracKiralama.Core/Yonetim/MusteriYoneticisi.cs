using AracKiralama.Core.Modeller;

namespace AracKiralama.Core.Yonetim
{
    public class MusteriYoneticisi
    {
        private readonly Dictionary<string, Musteri> musteriler = new Dictionary<string, Musteri>();

        public void MusteriEkle(Musteri musteri)
        {
            if (musteri == null)
                throw new ArgumentException("Müşteri bilgisi boş olamaz.");
            if (musteriler.ContainsKey(musteri.TcNo))
                throw new InvalidOperationException("Bu T.C. kimlik numarası ile kayıtlı müşteri var.");
            musteriler.Add(musteri.TcNo, musteri);
        }

        public List<Musteri> TumMusteriler()
        {
            return musteriler.Values.ToList();
        }
    }
}
