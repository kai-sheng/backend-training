-- ============================================================
-- 第 2 週第 2 天：查詢、新增、修改、刪除
-- ============================================================
USE LibraryDb;
GO

-- ---------- 查詢 ----------

-- 只要某幾個欄位
SELECT Title, Price FROM Books;

-- WHERE：加上條件。這就是上週你用 if 做的篩選。
SELECT Title, Price FROM Books WHERE Price > 400;

-- AND / OR：對應 C# 的 && 和 ||
SELECT Title, Price, Copies FROM Books WHERE Price < 500 AND Copies > 0;

-- 先猜：這個查詢會回傳哪幾本？
SELECT Title FROM Books WHERE GenreId = 1 OR Price < 300;

-- BETWEEN：在範圍內，兩端都包含
SELECT Title, Price FROM Books WHERE Price BETWEEN 300 AND 500;

-- IN：是這幾個值其中之一
SELECT Title, GenreId FROM Books WHERE GenreId IN (1, 3);

-- LIKE：文字比對。% 代表任意長度的任意文字。
SELECT Title FROM Books WHERE Title LIKE N'%入門%';

-- ORDER BY：排序。DESC 是由大到小，不寫或寫 ASC 是由小到大。
SELECT Title, Price FROM Books ORDER BY Price DESC;

-- 先猜：這個查詢的第一筆是哪一本？
SELECT Title, GenreId, Price FROM Books ORDER BY GenreId, Price DESC;

-- 計算欄位：AS 是幫結果的欄位取名字
SELECT Title, Price, Copies, Price * Copies AS TotalValue FROM Books;

-- ---------- 新增 ----------

INSERT INTO Books (Title, GenreId, Price, Copies)
VALUES (N'義大利麵聖經', 3, 520, 4);

-- ---------- 修改 ----------

-- 習慣：UPDATE 之前，先用同一個 WHERE 做 SELECT，確認會改到哪幾筆。
SELECT * FROM Books WHERE Id = 1;

UPDATE Books
SET Price = 650
WHERE Id = 1;

-- 一次改多個欄位
UPDATE Books
SET Title = N'C# 入門（第二版）', Copies = 5
WHERE Id = 1;

-- 用原本的值去算新的值：所有小說打 9 折
SELECT Title, Price FROM Books WHERE GenreId = 2;
UPDATE Books SET Price = Price * 0.9 WHERE GenreId = 2;
SELECT Title, Price FROM Books WHERE GenreId = 2;

-- ---------- 刪除 ----------

-- 同樣的習慣：先 SELECT，確認之後再把 SELECT * 換成 DELETE。
SELECT * FROM Books WHERE Title = N'義大利麵聖經';
DELETE FROM Books WHERE Title = N'義大利麵聖經';

-- 先猜：再新增一本書，它的 Id 會是多少？被刪掉的編號會被重新使用嗎？
INSERT INTO Books (Title, GenreId, Price, Copies) VALUES (N'甜點入門', 3, 380, 2);
SELECT * FROM Books;

-- 想一想（不要執行）：如果 UPDATE 或 DELETE 忘了寫 WHERE，會發生什麼事？
-- 第 6 天會示範，並教你怎麼保護自己。
