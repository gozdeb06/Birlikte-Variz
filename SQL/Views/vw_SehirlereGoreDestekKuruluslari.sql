CREATE VIEW vw_SehirlereGoreDestekKuruluslari
AS
SELECT
Sehir,
COUNT(*) AS KurulusSayisi
FROM DestekKuruluslari
GROUP BY Sehir;