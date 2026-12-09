CREATE PROCEDURE HakEkle
@HakBasligi NVARCHAR(200),
@Aciklama NVARCHAR(MAX),
@YasalDayanak NVARCHAR(250),
@KaynakLinki NVARCHAR(1000),
@KategoriID INT
AS
BEGIN
INSERT INTO KadinHaklari
(HakBasligi,Aciklama,YasalDayanak,KaynakLinki,KategoriID)
VALUES
(@HakBasligi,@Aciklama,@YasalDayanak,@KaynakLinki,@KategoriID)
END