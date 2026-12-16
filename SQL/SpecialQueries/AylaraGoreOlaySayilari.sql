SELECT 
YEAR (OlayTarihi) AS Yil,
MONTH(OlayTarihi) AS Ay,
COUNT(*) AS OlaySayisi
FROM Olaylar
GROUP BY YEAR(OlayTarihi),MONTH(OlayTarihi)
ORDER BY Yil ASC , Ay ASC;