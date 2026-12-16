CREATE VIEW vw_YaklasanEtkinlikler
AS
SELECT
EtkinlikAdi,
EtkinlikTarihi,
Sehir,
Konum,
Duzenleyen
FROM Etkinlikler
WHERE EtkinlikTarihi >= GETDATE();