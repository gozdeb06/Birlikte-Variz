USE [Birlikte Varız]
GO

/****** Object:  StoredProcedure [dbo].[KategoriEkle]    Script Date: 6.12.2026 21:02:21 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[KategoriEkle]
@KategoriAdi NVARCHAR(100),
@Aciklama NVARCHAR(500)
AS
BEGIN
INSERT INTO Kategoriler
(KategoriAdi, Aciklama)
VALUES
(@KategoriAdi,@Aciklama)
END
GO

