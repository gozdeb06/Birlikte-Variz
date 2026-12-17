USE [Birlikte Varız];
GO

CREATE OR ALTER PROCEDURE dbo.AylaraGoreOlaySayilari
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.vw_AylaraGoreOlaySayilari
    ORDER BY Yil ASC, Ay ASC;
END;
GO