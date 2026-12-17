USE [Birlikte Varız];
GO

CREATE OR ALTER PROCEDURE dbo.YaklasanEtkinlikler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.vw_YaklasanEtkinlikler
    ORDER BY EtkinlikTarihi ASC;
END;
GO