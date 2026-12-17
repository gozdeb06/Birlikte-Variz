USE [Birlikte Varız];
GO

CREATE OR ALTER PROCEDURE dbo.IstatistikOzet
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM Olaylar) AS OlaySayisi,

        (SELECT COUNT(*) FROM DestekKuruluslari) AS KurulusSayisi,

        (SELECT COUNT(*) FROM dbo.vw_YaklasanEtkinlikler)
        AS EtkinlikSayisi;
END;
GO