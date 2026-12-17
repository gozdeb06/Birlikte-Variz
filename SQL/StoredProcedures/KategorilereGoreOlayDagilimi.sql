USE [Birlikte Varız];
GO

CREATE OR ALTER PROCEDURE dbo.KategorilereGoreOlayDagilimi
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.vw_KategorilereGoreOlayDagilimi
    ORDER BY OlaySayisi DESC;
END;
GO