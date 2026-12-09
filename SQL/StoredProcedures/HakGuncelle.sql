CREATE PROCEDURE HakGuncelle
    @HakID INT,
    @HakBasligi NVARCHAR(200),
    @Aciklama NVARCHAR(MAX),
    @YasalDayanak NVARCHAR(250),
    @KaynakLinki NVARCHAR(1000),
    @KategoriID INT
AS
BEGIN
    UPDATE KadinHaklari
    SET HakBasligi = @HakBasligi,
    Aciklama = @Aciklama,
    YasalDayanak = @YasalDayanak,
    KaynakLinki = @KaynakLinki,
    KategoriID = @KategoriID
    WHERE HakID = @HakID
    END