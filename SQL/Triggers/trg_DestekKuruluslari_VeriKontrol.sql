USE [Birlikte Varız];
GO

CREATE OR ALTER TRIGGER dbo.trg_DestekKuruluslari_VeriKontrol
ON dbo.DestekKuruluslari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT ve UPDATE kontrolü
    IF EXISTS
    (
        SELECT 1
        FROM inserted
        WHERE LTRIM(RTRIM(KurulusAdi)) = N''
        OR LTRIM(RTRIM(Sehir)) = N''
        OR LTRIM(RTRIM(Aciklama)) = N''
    )
    BEGIN
        ;THROW 50005,
        N'Destek kuruluşunun zorunlu bilgileri boş bırakılamaz.', 1;
    END

    -- DELETE kontrolü
    IF NOT EXISTS (SELECT 1 FROM inserted)
    AND (SELECT COUNT(*) FROM deleted) > 1
    BEGIN
        ;THROW 50008,
        N'Tek seferde birden fazla kuruluş kaydı silinemez.', 1;
    END
END;
GO