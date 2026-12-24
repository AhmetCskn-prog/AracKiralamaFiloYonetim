# CY Oto Kiralama - Araç Kiralama ve Filo Yönetim Sistemi

BIL2109 Nesneye Yönelik Programlama dersi dönem projesi. C# ve Windows Forms (.NET 10) ile yazılmıştır.

![Filo ekranı](ekran_goruntuleri/ana_ekran.png)

## Neler yapılabiliyor?

- Otomobil, kamyonet, motosiklet ve elektrikli araç kaydı; bakıma alma ve bakıma kalan km takibi
- Bireysel (T.C. no) ve kurumsal (vergi no) müşteri kaydı, müşteri arama ve silme
- Üç kiralama paketi (Standart, Ekonomik, Sınırsız Km) ve üç kasko paketi (Temel, Geniş, Tam)
- Gün ve kilometreye göre kira hesabı; kampanya, sadakat ve kurumsal indirimleri
- Teslimde km aşımı, gecikme ve hasar bedeli (hasarın ne kadarını müşterinin ödeyeceğini kasko belirler)
- Yanlış açılan kiralamayı araç teslim alınmadan iptal etme
- Kurallar: ehliyet süresi kontrolü, kiradaki araç ve açık kiralaması olan müşteri silinemez
- Filo, müşteri, kiralama ve gelir raporları; raporu metin dosyasına kaydetme

![Kiralamalar](ekran_goruntuleri/kiralamalar.png)

![Yeni kiralama](ekran_goruntuleri/yeni_kiralama.png)

## Proje yapısı

| Proje | İçerik |
| --- | --- |
| `AracKiralama.Core` | Model sınıfları, arayüzler, paketler, hesaplama motoru, yönetici sınıflar |
| `AracKiralama.UI` | Yan menülü ana form, sayfalar ve diğer formlar |

Sınıf diyagramı ve açıklamalar `PROJE_RAPORU.pdf` dosyasındadır.

## Çalıştırma

Visual Studio ile `AracKiralamaFiloYonetim.sln` dosyasını açıp F5'e basın. .NET 10 SDK gerekir.

Komut satırından:

```
dotnet run --project AracKiralama.UI
```

Kayıtlar bellekte tutulur; program her açıldığında örnek verilerle başlar.

Formlarda Enter kaydet, Esc vazgeç olarak çalışır.

## Grup

- Ahmet Coşkun: Backend ve OOP mimarisi (`AracKiralama.Core`)
- Adem Selim Yağlı: Arayüz ve entegrasyon (`AracKiralama.UI`)
