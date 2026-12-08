# Sınav Takip

C# Windows Forms ve SQL Server ile yaptığım öğretmen ve öğrenci girişli basit bir sınav uygulaması. Öğretmen soru ekliyor, öğrenci giriş yapıp sınava giriyor ve sonucu veritabanına kaydediliyor.

## Özellikler

- Kullanıcı adı ve şifre ile giriş, role göre (öğretmen / öğrenci) farklı ekran açılıyor
- Öğretmen: 4 şıklı (A, B, C, D) soru ve doğru cevabı ekleyebiliyor, eklenen sorular tabloda listeleniyor
- Öğrenci: sorular sırayla tek tek gösteriliyor, şık seçmeden sonraki soruya geçilemiyor
- Sınav bitince doğru, yanlış ve 100 üzerinden puan gösteriliyor ve sonuç kaydediliyor

## Kullanılanlar

- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)

## Formlar

| Form | Görevi |
|---|---|
| Form1 | Giriş ekranı |
| frmOgretmen | Soru ekleme |
| frmOgrenci | Sınav ekranı |

## Veritabanı

Veritabanının adı `SinavTakipSistemi`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLKULLANICILAR | KULLANICIID, KULLANICIADI, SIFRE, ROL |
| TBLSORULAR | SORUID, SORU, A, B, C, D, DOGRU |
| TBLSONUCLAR | SONUCID, KULLANICIID, DOGRU, YANLIS, PUAN |

`ROL` sütunu öğrenciler için `Ogrenci`, öğretmenler için başka bir değer (örneğin `Ogretmen`) olmalı.

## Çalıştırma

1. SQL Server'da `SinavTakipSistemi` veritabanını ve yukarıdaki tabloları oluşturun, en az bir öğretmen ve bir öğrenci kullanıcısı ekleyin.
2. Formlardaki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. `SinavTakip.sln` dosyasını Visual Studio ile açıp çalıştırın.
