CREATE PROCEDURE KurulusGuncelle
@KurulusID INT,
@KurulusAdi NVARCHAR(150),
@Aciklama NVARCHAR(MAX),
@Sehir NVARCHAR(50),
@Telefon NVARCHAR(20),
@Adres NVARCHAR(500),
@WebSitesi NVARCHAR(1000),
@KategoriID INT
AS
BEGIN
UPDATE DestekKuruluslari
SET KurulusAdi = @KurulusAdi,
Aciklama = @Aciklama,
Sehir = @Sehir,
Telefon = @Telefon,
Adres = @Adres,
WebSitesi = @WebSitesi,
KategoriID = @KategoriID
WHERE @KurulusID = @KurulusID
END