SELECT 
EtkinlikAdi,
EtkinlikTarihi,
Sehir,
Konum,
Duzenleyen
FROM Etkinlikler
WHERE EtkinlikTarihi >= GETDATE()
ORDER BY EtkinlikTarihi ASC;