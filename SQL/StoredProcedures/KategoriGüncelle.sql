USE [Birlikte Varız]
GO

/****** Object:  StoredProcedure [dbo].[KategoriGuncelle]    Script Date: 6.12.2026 21:06:46 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[KategoriGuncelle]
@KategoriID INT,
@KategoriAdi NVARCHAR(100),
@Aciklama NVARCHAR(500)
AS
BEGIN
UPDATE Kategoriler
SET KategoriAdi = @KategoriAdi,
Aciklama =@Aciklama
WHERE KategoriID = @KategoriID
END
GO

