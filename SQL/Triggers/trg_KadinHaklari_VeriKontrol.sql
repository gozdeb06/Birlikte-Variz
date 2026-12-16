USE [Birlikte Varız];
GO

CREATE OR ALTER TRIGGER dbo.trg_KadinHaklari_VeriKontrol
ON dbo.KadinHaklari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT ve UPDATE kontrolü
    IF EXISTS
    (
        SELECT 1
        FROM inserted
        WHERE LTRIM(RTRIM(HakBasligi)) = N''
        OR LTRIM(RTRIM(Aciklama)) = N''
        OR LTRIM(RTRIM(YasalDayanak)) = N''
        OR LTRIM(RTRIM(KaynakLinki)) = N''
    )
    BEGIN
        ;THROW 50004,
        N'Kadın haklarına ait zorunlu bilgiler boş bırakılamaz.', 1;
    END

    -- DELETE kontrolü
    IF NOT EXISTS (SELECT 1 FROM inserted)
    AND (SELECT COUNT(*) FROM deleted) > 1
    BEGIN
        ;THROW 50007,
        N'Tek seferde birden fazla hak kaydı silinemez.', 1;
    END
END;
GO