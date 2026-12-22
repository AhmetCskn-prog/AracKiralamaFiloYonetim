namespace AracKiralama.UI
{
    // Ana formdaki menüden açılan sayfalar bu arayüzü uygular.
    // Sayfa her açıldığında Yenile() çağrılır ve listeler güncellenir.
    public interface ISayfa
    {
        void Yenile();
    }
}
