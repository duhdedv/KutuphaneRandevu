-- Kütüphanecim Projesi Veritabanı Oluşturma Scripti
-- Bu dosyayı SQL Server Management Studio (SSMS) üzerinden çalıştırarak veritabanını oluşturabilirsiniz.

CREATE DATABASE KutuphaneDB;
GO

USE KutuphaneDB;
GO

-- 1. Kitaplar Tablosu
CREATE TABLE Kitaplar (
    KitapID INT IDENTITY(1,1) PRIMARY KEY,
    ISBN NVARCHAR(20),
    KitapAdi NVARCHAR(200) NOT NULL,
    YazarAdi NVARCHAR(150) NOT NULL,
    YayineviAdi NVARCHAR(150),
    YayinYili INT,
    Kategori NVARCHAR(80),
    AdetMevcut INT NOT NULL,
    AdetMusait INT NOT NULL,
    Aciklama NVARCHAR(MAX)
);
GO

-- 2. Uyeler Tablosu
CREATE TABLE Uyeler (
    UyeID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(80) NOT NULL,
    Soyad NVARCHAR(80) NOT NULL,
    TcKimlik CHAR(11),
    Telefon NVARCHAR(20),
    Email NVARCHAR(150),
    KayitTarihi DATETIME DEFAULT GETDATE(),
    Aktif BIT DEFAULT 1 -- 1=Aktif, 0=Pasif (silinmiş)
);
GO

-- 3. OduncIslemleri Tablosu
CREATE TABLE OduncIslemleri (
    IslemID INT IDENTITY(1,1) PRIMARY KEY,
    KitapID INT FOREIGN KEY REFERENCES Kitaplar(KitapID),
    UyeID INT FOREIGN KEY REFERENCES Uyeler(UyeID),
    OduncTarihi DATETIME DEFAULT GETDATE(),
    IadeTarihiPlan DATETIME NOT NULL,
    IadeTarihiGercek DATETIME NULL,
    Durum NVARCHAR(20) DEFAULT 'Oduncte' -- Oduncte / Iade Edildi / Gecikmis
);
GO

-- ÖRNEK VERİLER (10 Kitap, 5 Üye)

INSERT INTO Kitaplar (ISBN, KitapAdi, YazarAdi, YayineviAdi, YayinYili, Kategori, AdetMevcut, AdetMusait, Aciklama) VALUES
('978-975-07-3363-0', '1984', 'George Orwell', 'Can Yayınları', 2017, 'Roman', 5, 5, 'Distopik klasik'),
('978-975-08-0000-0', 'Simyacı', 'Paulo Coelho', 'Can Yayınları', 2010, 'Roman', 3, 3, 'Bir arayış hikayesi'),
('978-605-360-000-0', 'Sefiller', 'Victor Hugo', 'İş Bankası Kültür Yayınları', 2015, 'Roman', 2, 2, 'Dünya klasiği'),
('978-9944-88-000-0', 'Suç ve Ceza', 'Fyodor Dostoyevski', 'İş Bankası Kültür Yayınları', 2018, 'Roman', 4, 4, 'Psikolojik tahliller'),
('978-975-458-000-0', 'Kürk Mantolu Madonna', 'Sabahattin Ali', 'YKY', 2020, 'Roman', 10, 10, 'Türk edebiyatı klasiği'),
('978-605-141-000-0', 'Sapiens', 'Yuval Noah Harari', 'Kolektif Kitap', 2015, 'Bilim', 6, 6, 'İnsanlığın kısa tarihi'),
('978-975-342-000-0', 'Zamanın Kısa Tarihi', 'Stephen Hawking', 'Alfa', 2014, 'Bilim', 2, 2, 'Evrenin sırları'),
('978-975-289-000-0', 'Küçük Prens', 'Antoine de Saint-Exupéry', 'Can Yayınları', 2016, 'Çocuk', 8, 8, 'Felsefi masal'),
('978-975-995-000-0', 'Şeker Portakalı', 'José Mauro de Vasconcelos', 'Can Yayınları', 2019, 'Roman', 5, 5, 'Duygusal bir hikaye'),
('978-605-332-000-0', 'Nutuk', 'Mustafa Kemal Atatürk', 'İş Bankası Kültür Yayınları', 2018, 'Tarih', 7, 7, 'Yakın tarih');
GO

INSERT INTO Uyeler (Ad, Soyad, TcKimlik, Telefon, Email, KayitTarihi, Aktif) VALUES
('Ahmet', 'Yılmaz', '12345678901', '5551234567', 'ahmet@email.com', GETDATE(), 1),
('Ayşe', 'Demir', '23456789012', '5559876543', 'ayse@email.com', GETDATE(), 1),
('Mehmet', 'Kaya', '34567890123', '5554567890', 'mehmet@email.com', GETDATE(), 1),
('Fatma', 'Çelik', '45678901234', '5557890123', 'fatma@email.com', GETDATE(), 1),
('Ali', 'Öztürk', '56789012345', '5553216549', 'ali@email.com', GETDATE(), 1);
GO
