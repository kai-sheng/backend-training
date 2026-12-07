-- ============================================================
-- 第 2 週第 6 天：常見錯誤和安全習慣
-- ============================================================
USE LibraryDb;
GO

-- ---------- 錯誤 1：UPDATE / DELETE 忘了寫 WHERE ----------

-- 交易（transaction）：BEGIN TRANSACTION 之後做的修改都還沒「定案」。
-- ROLLBACK 是全部取消，COMMIT 是確定。
-- 一次執行一段，觀察每一步的結果。

BEGIN TRANSACTION;

-- 本來只想改 Id = 1 的價格，但是忘了寫 WHERE
UPDATE Books SET Price = 0;

-- 先猜：現在有幾本書的價格變成 0？
SELECT Title, Price FROM Books;

-- 還好有交易。取消剛才的修改：
ROLLBACK;

-- 價格都回來了
SELECT Title, Price FROM Books;

-- 安全的修改流程：
--   1. 先用同樣的 WHERE 做 SELECT，確認會影響哪幾筆
--   2. BEGIN TRANSACTION
--   3. 執行 UPDATE 或 DELETE，看訊息顯示影響了幾筆
--   4. 再 SELECT 一次確認結果
--   5. 對了就 COMMIT，不對就 ROLLBACK

SELECT * FROM Books WHERE Id = 1;

BEGIN TRANSACTION;
UPDATE Books SET Price = 700 WHERE Id = 1;
SELECT * FROM Books WHERE Id = 1;
COMMIT;

-- ---------- 錯誤 2：JOIN 忘了寫怎麼對上 ----------

-- 先猜：Books 有幾筆、Genres 有幾筆？這個查詢會回傳幾筆？
SELECT b.Title, g.Name
FROM Books AS b, Genres AS g;

-- 沒有說怎麼對上，資料庫就把每一本書跟每一個類別都配一次。
-- 報表數字突然變成好幾倍的時候，先檢查 JOIN 的條件。

-- ---------- 錯誤 3：LEFT JOIN 之後，在 WHERE 篩選右邊的表 ----------

-- 目的：列出所有類別，以及每個類別「價格超過 400」的書。沒有的類別也要出現。
-- 先猜：這個查詢做得到嗎？
SELECT g.Name, b.Title, b.Price
FROM Genres AS g
LEFT JOIN Books AS b ON b.GenreId = g.Id
WHERE b.Price > 400;

-- 沒有書的類別，b.Price 是 NULL，NULL > 400 不成立，整列被 WHERE 篩掉了。
-- 條件要放在 ON 裡面：
SELECT g.Name, b.Title, b.Price
FROM Genres AS g
LEFT JOIN Books AS b ON b.GenreId = g.Id AND b.Price > 400;

-- ---------- 錯誤 4：COUNT(*) 把「沒有」也算成 1 ----------

-- 新增一個沒有任何書的類別
INSERT INTO Genres (Name) VALUES (N'童書');

-- 先猜：「童書」在下面兩個查詢裡的數字各是多少？

SELECT g.Name, COUNT(*) AS BookCount
FROM Genres AS g
LEFT JOIN Books AS b ON b.GenreId = g.Id
GROUP BY g.Name;

SELECT g.Name, COUNT(b.Id) AS BookCount
FROM Genres AS g
LEFT JOIN Books AS b ON b.GenreId = g.Id
GROUP BY g.Name;

-- COUNT(*) 數的是「有幾列」，LEFT JOIN 對不上的類別還是有一列。
-- COUNT(b.Id) 數的是「b.Id 不是 NULL 的有幾列」。
