CREATE VIEW vw_EnFazlaEtkinlikDuzenleyen
AS
SELECT TOP 1 WITH TIES
Duzenleyen,
COUNT(*) AS EtkinlikSayisi
FROM Etkinlikler
GROUP BY Duzenleyen
ORDER BY EtkinlikSayisi DESC;