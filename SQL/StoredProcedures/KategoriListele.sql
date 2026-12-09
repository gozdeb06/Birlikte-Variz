USE [Birlikte Varız]
GO

/****** Object:  StoredProcedure [dbo].[KategoriListele]    Script Date: 6.12.2026 21:03:13 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

Create Procedure [dbo].[KategoriListele]
AS
BEGIN
select * From Kategoriler
END
GO

