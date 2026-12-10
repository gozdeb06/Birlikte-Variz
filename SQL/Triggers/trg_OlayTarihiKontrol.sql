CREATE TRIGGER trg_OlayTarihiKontrol
ON Olaylar
AFTER INSERT, UPDATE
AS
BEGIN
SET NOCOUNT ON;
IF EXISTS
(
SELECT 1 
FROM inserted 
WHERE OlayTarihi> CAST(GETDATE()AS DATE)
)
 BEGIN
 ROLLBACK TRANSACTION;
 THROW 50001,N'Olay tarihi bugünden ileri olamaz!',1;
 END
 END;