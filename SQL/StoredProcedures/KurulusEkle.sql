CREATE PROCEDURE KurulusEkle
@KurulusAdi NVARCHAR(150),
@Aciklama NVARCHAR(MAX),
@Sehir NVARCHAR(50),
@Telefon NVARCHAR(20),
@Adres NVARCHAR(500),
@WebSitesi NVARCHAR(1000),
@KategoriID INT
AS
BEGIN
INSERT INTO DestekKuruluslari
(KurulusAdi,Aciklama,Sehir,Telefon,Adres,WebSitesi,KategoriID)
VALUES
(@KurulusAdi,@Aciklama,@Sehir,@Telefon,@Adres,@WebSitesi,@KategoriID)
END