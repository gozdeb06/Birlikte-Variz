CREATE VIEW vw_EnFazlaOlayKaydiOlanSehir
AS
SELECT TOP 1 WITH TIES
    Sehir,
    COUNT(*) AS OlaySayisi
FROM Olaylar
GROUP BY Sehir
ORDER BY OlaySayisi DESC;