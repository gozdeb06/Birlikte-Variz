USE [Birlikte Varız];
GO

CREATE OR ALTER PROCEDURE dbo.EnFazlaOlayKaydiOlanSehir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.vw_EnFazlaOlayKaydiOlanSehir;
END;
GO