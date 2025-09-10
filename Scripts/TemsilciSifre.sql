INSERT INTO [dbo].[Kullanicilar] (TcNo,SifreHash,SifreTuzu,KullaniciTipi) VALUES(
    12345678900,'GG20jZI6h7Du713UUTtWpZNvf6BzVb1S6T1blPGV6pg=','QnMfqFUIdTc1IwwD6AH1tg==','Temsilci'
);

INSERT INTO [dbo].[Kullanicilar] (TcNo,SifreHash,SifreTuzu,KullaniciTipi) VALUES(
    12345678900,'d9Kk09PB55Gwyivq8ON/M5RNwpqmI0zcS5gfNaKDCcw=','SxYIQ3d7xFbT6G6JP12t/g==','Temsilci'
);

SELECT Id, TcNo, KullaniciTipi, SifreHash FROM [dbo].[Kullanicilar] WHERE TcNo = '12345678900';

DELETE FROM [dbo].[Kullanicilar]
WHERE Id = 2;

INSERT INTO [dbo].[Kullanicilar] (TcNo,SifreHash,SifreTuzu,KullaniciTipi) VALUES(
    45678912345,'d9Kk09PB55Gwyivq8ON/M5RNwpqmI0zcS5gfNaKDCcw=','SxYIQ3d7xFbT6G6JP12t/g==','Temsilci'
); -- 321987
