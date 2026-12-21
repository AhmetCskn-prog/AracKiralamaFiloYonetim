namespace AracKiralama.Core.Arayuzler
{
    // Ödemesi alınabilen işlemler için.
    public interface IOdenebilir
    {
        decimal OdenecekTutar { get; }

        bool OdendiMi { get; }

        void OdemeYap();
    }
}
