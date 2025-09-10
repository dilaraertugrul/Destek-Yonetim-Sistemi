SELECT *
FROM Talepler
WHERE Aciklama LIKE '%Fatura%';

SELECT *
FROM Talepler
WHERE Aciklama LIKE '%hesap%' OR Aciklama LIKE '%hareketler%';
