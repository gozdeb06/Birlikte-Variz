USE [Birlikte Varız];
GO

CREATE OR ALTER PROCEDURE dbo.SehirlereGoreDestekKuruluslari
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.vw_SehirlereGoreDestekKuruluslari
    ORDER BY KurulusSayisi DESC;
END;
GO