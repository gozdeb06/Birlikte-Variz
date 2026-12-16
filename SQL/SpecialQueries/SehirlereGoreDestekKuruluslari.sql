SELECT
sehir,
COUNT(*) AS KurulusSayisi
FROM DestekKuruluslari
GROUP BY Sehir
ORDER BY KurulusSayisi DESC;