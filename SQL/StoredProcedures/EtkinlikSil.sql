CREATE PROCEDURE EtkinlikSil
@EtkinlikID INT 
AS
BEGIN
DELETE FROM Etkinlikler
WHERE EtkinlikID = @EtkinlikID
END