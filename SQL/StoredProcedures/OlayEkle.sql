CREATE PROCEDURE OlayEkle
@Baslik NVARCHAR(200),
@Aciklama NVARCHAR(MAX),
@Sehir NVARCHAR (50),
@OlayTarihi DATE,
@KaynakLinki NVARCHAR(1000),
@KategoriID INT
AS
BEGIN
INSERT INTO Olaylar
(Baslik,Aciklama,Sehir,OlayTarihi,KaynakLinki,KategoriID)
VALUES
(@Baslik,@Aciklama,@Sehir,@OlayTarihi,@KaynakLinki,@KategoriID)
END