CREATE PROCEDURE KurulusSil
@KurulusID INT
AS
BEGIN
DELETE FROM DestekKuruluslari
WHERE KurulusID = @KurulusID
END