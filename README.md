# Abonelik Takip

C# Windows Forms ve SQL Server ile yaptığım basit bir abonelik takip uygulaması. Netflix, Spotify, spor salonu gibi aylık ödenen abonelikler kaydediliyor, aylık toplam harcama ve bir sonraki ödemeye kaç gün kaldığı gösteriliyor.

## Özellikler

- Abonelik ekleme, güncelleme ve silme (ad, aylık ücret, ödeme günü)
- Tabloda satıra çift tıklayınca abonelik bilgileri kutulara geliyor
- Tüm aboneliklerin aylık toplam tutarı ekranın altında gösteriliyor
- Seçilen abonelik için ödemeye kaç gün kaldığı hesaplanıyor (bu ayın ödeme günü geçtiyse bir sonraki aya bakılıyor)

## Kullanılanlar

- C# / Windows Forms (.NET Framework)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)

## Veritabanı

Veritabanının adı `OdemeDB`. Tablo:

| Tablo | Sütunlar |
|---|---|
| TBLABONELER | ID, AD, UCRET, ODEMEGUNU |

## Çalıştırma

1. SQL Server'da `OdemeDB` veritabanını ve yukarıdaki tabloyu oluşturun.
2. `Form1.cs` içindeki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. `AbonelikProje.sln` dosyasını Visual Studio ile açıp çalıştırın.
