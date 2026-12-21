namespace AracKiralama.Core.Arayuzler
{
    // Sadece kampanyaya dahil olan araç türleri uygular (Otomobil, ElektrikliArac).
    public interface IKampanyalanabilir
    {
        string KampanyaAciklamasi { get; }

        decimal KampanyaIndirimiHesapla(int gun, decimal kiraBedeli);
    }
}
