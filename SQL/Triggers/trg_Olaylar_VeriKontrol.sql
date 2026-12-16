USE [Birlikte Varız];
GO

CREATE OR ALTER TRIGGER dbo.trg_Olaylar_VeriKontrol
ON dbo.Olaylar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted
        WHERE LTRIM(RTRIM(Baslik)) = N''
        OR LTRIM(RTRIM(Sehir)) = N''
        OR LTRIM(RTRIM(Aciklama)) = N''
        OR LTRIM(RTRIM(KaynakLinki)) = N''
    )
    BEGIN
        ;THROW 50003,
        N'Olay bilgileri boş bırakılamaz.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM inserted)
    AND (SELECT COUNT(*) FROM deleted) > 1
    BEGIN
        ;THROW 50006,
        N'Tek seferde birden fazla olay kaydı silinemez.', 1;
    END
END;
GO