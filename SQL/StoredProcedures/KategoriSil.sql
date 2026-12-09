Alter PROCEDURE KategoriSil
@KategoriID INT 
AS 
BEGIN
DELETE FROM Kategoriler
WHERE KategoriID = @KategoriID
END