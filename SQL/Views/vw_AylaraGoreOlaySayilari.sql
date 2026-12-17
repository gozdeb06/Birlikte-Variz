CREATE VIEW [dbo].[vw_AylaraGoreOlaySayilari]
AS
SELECT
    YEAR(OlayTarihi) AS Yil,
    MONTH(OlayTarihi) AS Ay,
    COUNT(*) AS OlaySayisi
FROM Olaylar
GROUP BY YEAR(OlayTarihi), MONTH(OlayTarihi);
GO
