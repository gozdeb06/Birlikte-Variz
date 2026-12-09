CREATE PROCEDURE EtkinlikEkle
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
INSERT INTO Etkinlikler
(EtkinlikAdi, Aciklama, EtkinlikTarihi,
     Sehir, Konum, Duzenleyen, KatilimLinki, KategoriID)
    VALUES
    (@EtkinlikAdi, @Aciklama, @EtkinlikTarihi,
     @Sehir, @Konum, @Duzenleyen, @KatilimLinki, @KategoriID)
END
