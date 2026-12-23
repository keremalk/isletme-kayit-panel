# İşletme Kayıt Paneli (`isletme-kayit-paneli`)

C# Windows Forms (.NET Framework 4.7.2) ve SQL Server (ADO.NET) kullanılarak geliştirilmiş masaüstü kullanıcı/üye kayıt, arama ve profil görseli yönetim uygulamasıdır.

## Ekran Görüntüleri

- **Kayıt listesi ve varsayılan profil görseli:** Seçili kullanıcının (`id`, `ad`, `soyad`, `eposta`) bilgileri form alanlarına aktarılır ve `images/default.jpg` varsayılan görseli görüntülenir[cite: 12].
- **Yeni kayıt ekleme akışı:** `Ekle` işlemi sonrası `DataGridView` güncellenir, alanlar temizlenir ve kullanıcıya onay mesajı gösterilir[cite: 13].

> İstersen repoya `docs/` veya `screenshots/` klasörü açıp ekran görüntülerini ekleyerek alttaki yolları güncelleyebilirsin:
> ```markdown
> ![Kayıt Listesi ve Görsel](screenshots/uygulama1.png)
> ![Kayıt Ekleme Onayı](screenshots/uygulama2.png)
> ```

## Özellikler

- **CRUD İşlemleri:** `Ekle`, `Güncelle`, `Sil` ve `Temizle` butonlarıyla `dbo.kayit` tablosu üzerinde tam yönetim[cite: 4, 12, 13].
- **Çoklu Arama:** `ID`, `Adı`, `Soyadı` veya `E-posta` alanlarından herhangi birine göre kayıt sorgulama[cite: 12].
- **Tablo Entegrasyonu:** `DataGridView` üzerinden satıra tıklayarak verileri forma ve `PictureBox` bileşenine yükleme[cite: 12].
- **Taşınabilir Görsel Yönetimi:** Seçilen görseller `GUID` adıyla çıktı klasöründeki `images/` altına kopyalanır; seçim yapılmazsa veritabanına makineye bağımlı tam yol yerine göreceli `images/default.jpg` kaydedilir[cite: 12, 13].

## Kullanılan Teknolojiler

- C# / Windows Forms (`.NET Framework 4.7.2`)[cite: 8]
- `System.Data.SqlClient` (ADO.NET)
- Microsoft SQL Server (`project` veritabanı, `dbo.kayit` tablosu)[cite: 4]
- `System.Configuration` (`App.config` üzerinden bağlantı dizesi)[cite: 8]

## Veritabanı Kurulumu

SQL Server Management Studio (SSMS) üzerinde `project` veritabanını oluşturup `dbo.kayit` tablosunu tanımlayın:

```sql
CREATE DATABASE project;
GO

USE project;
GO

CREATE TABLE dbo.kayit (
    id INT PRIMARY KEY,
    ad VARCHAR(50) NOT NULL,
    soyad VARCHAR(50) NOT NULL,
    eposta VARCHAR(100) UNIQUE,
    resim VARCHAR(255)
);
