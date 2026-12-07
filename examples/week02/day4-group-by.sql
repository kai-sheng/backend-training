-- ============================================================
-- 第 2 週第 4 天：統計和報表
-- ============================================================
USE LibraryDb;
GO

-- ---------- 聚合函式：把很多筆算成一個數字 ----------

SELECT COUNT(*) AS BookCount FROM Books;

SELECT
    COUNT(*) AS BookCount,
    SUM(Copies) AS TotalCopies,
    AVG(Price) AS AveragePrice,
    MAX(Price) AS HighestPrice,
    MIN(Price) AS LowestPrice
FROM Books;

-- 上週第 2 天的困難題，你用迴圈一筆一筆加。資料庫一行就算完了。
SELECT SUM(Price * Copies) AS TotalValue FROM Books;

-- ---------- GROUP BY：分組之後，每一組各算一次 ----------

-- 每個類別有幾本書
SELECT GenreId, COUNT(*) AS BookCount
FROM Books
GROUP BY GenreId;

-- 配合 JOIN，顯示類別名稱
SELECT g.Name, COUNT(*) AS BookCount, AVG(b.Price) AS AveragePrice
FROM Books AS b
INNER JOIN Genres AS g ON b.GenreId = g.Id
GROUP BY g.Name;

-- 先猜：下面這個查詢會成功嗎？執行看看，讀錯誤訊息。
-- SELECT g.Name, b.Title, COUNT(*) FROM Books AS b INNER JOIN Genres AS g ON b.GenreId = g.Id GROUP BY g.Name;

-- 規則：SELECT 裡的欄位，要嘛出現在 GROUP BY，要嘛包在聚合函式裡。
-- 想想看為什麼：一組裡有很多本書，Title 要顯示哪一本？

-- ROUND：四捨五入。第二個數字是小數位數。
SELECT g.Name, ROUND(AVG(b.Price), 0) AS AveragePrice
FROM Books AS b
INNER JOIN Genres AS g ON b.GenreId = g.Id
GROUP BY g.Name
ORDER BY AveragePrice DESC;

-- ---------- HAVING：對分組之後的結果下條件 ----------

-- WHERE 是分組「之前」篩選每一筆，HAVING 是分組「之後」篩選每一組。
SELECT g.Name, COUNT(*) AS BookCount
FROM Books AS b
INNER JOIN Genres AS g ON b.GenreId = g.Id
GROUP BY g.Name
HAVING COUNT(*) >= 2;

-- 先猜：這個查詢在算什麼？WHERE 和 HAVING 各篩掉了什麼？
SELECT g.Name, COUNT(*) AS BookCount
FROM Books AS b
INNER JOIN Genres AS g ON b.GenreId = g.Id
WHERE b.Copies > 0
GROUP BY g.Name
HAVING COUNT(*) >= 2;

-- ---------- TOP：只取前幾筆 ----------

SELECT TOP 3 Title, Price
FROM Books
ORDER BY Price DESC;

-- 先猜：「旅遊」這個類別沒有書，它會出現在這份報表裡嗎？
-- 把 INNER JOIN 換成從 Genres 出發的 LEFT JOIN 試試看，COUNT(*) 和 COUNT(b.Id) 的結果有什麼不同？
SELECT g.Name, COUNT(*) AS BookCount
FROM Books AS b
INNER JOIN Genres AS g ON b.GenreId = g.Id
GROUP BY g.Name;
