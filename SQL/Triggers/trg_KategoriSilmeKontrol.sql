USE [Birlikte Varız];
GO

CREATE OR ALTER TRIGGER dbo.trg_KategoriSilmeKontrol
ON dbo.Kategoriler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM deleted d
        WHERE
            EXISTS (SELECT 1 FROM dbo.Olaylar
                    WHERE KategoriID = d.KategoriID)
            OR
            EXISTS (SELECT 1 FROM dbo.KadinHaklari
                    WHERE KategoriID = d.KategoriID)
            OR
            EXISTS (SELECT 1 FROM dbo.DestekKuruluslari
                    WHERE KategoriID = d.KategoriID)
            OR
            EXISTS (SELECT 1 FROM dbo.Etkinlikler
                    WHERE KategoriID = d.KategoriID)
    )
    BEGIN
    ;THROW 50002, N'Bu kategoriye bağlı kayıtlar bulunduğu için silinemez.', 1;
END

    DELETE K
    FROM dbo.Kategoriler K
    INNER JOIN deleted d
        ON K.KategoriID = d.KategoriID;
END;
GO