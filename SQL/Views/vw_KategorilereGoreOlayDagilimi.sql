CREATE VIEW vw_KategorilereGoreOlayDagilimi
AS
SELECT
K.KategoriAdi,
COUNT(O.OlayID) AS OlaySayisi
FROM Kategoriler K
LEFT JOIN Olaylar O
ON K.KategoriID = O.KategoriID
GROUP BY K.KategoriID, K.KategoriAdi;