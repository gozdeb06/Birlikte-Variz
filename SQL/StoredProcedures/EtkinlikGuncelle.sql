CREATE PROCEDURE EtkinlikGuncelle
@EtkinlikID INT,
    @EtkinlikAdi NVARCHAR(200),
    @Aciklama NVARCHAR(MAX),
    @EtkinlikTarihi DATETIME,
    @Sehir NVARCHAR(50),
    @Konum NVARCHAR(250),
    @Duzenleyen NVARCHAR(150),
    @KatilimLinki NVARCHAR(1000),
    @KategoriID INT
AS
BEGIN
    UPDATE Etkinlikler
    SET EtkinlikAdi = @EtkinlikAdi,
        Aciklama = @Aciklama,
        EtkinlikTarihi = @EtkinlikTarihi,
        Sehir = @Sehir,
        Konum = @Konum,
        Duzenleyen = @Duzenleyen,
        KatilimLinki = @KatilimLinki,
        KategoriID = @KategoriID
    WHERE EtkinlikID = @EtkinlikID
END