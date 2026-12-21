# Araç Kiralama ve Filo Yönetim Sistemi

BIL2109 Nesneye Yönelik Programlama dersi dönem projesi. C# ve Windows Forms ile yazılmıştır.

![Ana ekran](ekran_goruntuleri/ana_ekran.png)

## Özellikler

- Otomobil, kamyonet, motosiklet ve elektrikli araç kaydı
- Araç arama, bakıma alma, ücret güncelleme
- Müşteri kaydı ve ehliyet yılı kontrolü
- Üç kiralama paketi ve üç kasko paketi
- Gün ve kilometreye göre kira hesaplama, teslimde gecikme ve km aşım bedeli
- Filo, müşteri, kiralama ve gelir raporları

![Yeni kiralama](ekran_goruntuleri/yeni_kiralama.png)

## Proje yapısı

| Klasör | İçerik |
| --- | --- |
| `AracKiralama.Core` | Model sınıfları, arayüzler, paketler, hesaplama motoru, yönetici sınıflar |
| `AracKiralama.UI` | Windows Forms ekranları |

Sınıf diyagramı ve açıklamalar `PROJE_RAPORU.pdf` dosyasındadır.

## Çalıştırma

Visual Studio 2022 ile `AracKiralamaFiloYonetim.sln` dosyasını açıp F5'e basın. .NET 8 SDK gerekir.

Komut satırından:

```
dotnet run --project AracKiralama.UI
```

Kayıtlar bellekte tutulur, program her açıldığında örnek verilerle başlar.

## Grup

- Ahmet Coşkun: Backend ve OOP mimarisi (`AracKiralama.Core`)
- Adem Selim Yağlı: Arayüz ve entegrasyon (`AracKiralama.UI`)
