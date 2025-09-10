DELETE FROM [dbo].[MusteriDetay];

DROP TABLE IF EXISTS [dbo].[MusteriDetay];

CREATE TABLE [dbo].[MusteriDetay] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [KullaniciId] INT            NOT NULL, -- Kullanicilar tablosundaki ilgili kullanıcının ID'si
    [Ad]          NVARCHAR (50)  NOT NULL,
    [Soyad]       NVARCHAR (50)  NOT NULL,
    [Eposta]      NVARCHAR (100) NOT NULL,
    [Telefon]     NVARCHAR (15)  NOT NULL,
    [Adres]       NVARCHAR (MAX) NULL,
    [KayitTarihi] DATETIME2 (7)  DEFAULT (getdate()) NULL,
    CONSTRAINT [PK_MusteriDetay] PRIMARY KEY CLUSTERED ([Id] ASC),
    -- Kullanicilar tablosuna yabancı anahtar ilişkisi
    CONSTRAINT [FK_MusteriDetay_Kullanicilar] FOREIGN KEY ([KullaniciId]) REFERENCES [dbo].[Kullanicilar]([Id])
);
