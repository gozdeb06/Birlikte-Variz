USE [Birlikte Varız];
GO

CREATE OR ALTER PROCEDURE dbo.EnFazlaEtkinlikDuzenleyen
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.vw_EnFazlaEtkinlikDuzenleyen;
END;
GO