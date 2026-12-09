CREATE PROCEDURE OlayGuncelle
@OlayID INT,
@Baslik NVARCHAR(200),
@Aciklama NVARCHAR(MAX),
@Sehir NVARCHAR(50),
@OlayTarihi DATE,
@KaynakLinki NVARCHAR(1000),
@KategoriID INT
AS
BEGIN
UPDATE Olaylar
SET Baslik = @Baslik,
Aciklama = @Aciklama,
Sehir = @Sehir,
OlayTarihi = @OlayTarihi,
KaynakLinki = @KaynakLinki,
KategoriID = @KAtegoriID
WHERE OlayID = @OlayID
END