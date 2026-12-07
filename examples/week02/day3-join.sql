-- ============================================================
-- 第 2 週第 3 天：外鍵和 JOIN
-- ============================================================
USE LibraryDb;
GO

-- ---------- 外鍵 ----------

-- 第 1 天的問題：GenreId 填 99 也能新增。
-- 外鍵（FOREIGN KEY）告訴資料庫：Books.GenreId 一定要是 Genres 裡存在的 Id。

-- 如果第 1 天那筆 GenreId = 99 的書還在，要先刪掉，不然外鍵會加不上去。
DELETE FROM Books WHERE GenreId NOT IN (SELECT Id FROM Genres);

ALTER TABLE Books
ADD CONSTRAINT FK_Books_Genres FOREIGN KEY (GenreId) REFERENCES Genres (Id);
GO

-- 先猜：下面兩段各會發生什麼事？一次執行一段，讀錯誤訊息。

-- (1) 新增一本類別不存在的書
-- INSERT INTO Books (Title, GenreId, Price, Copies) VALUES (N'不存在的類別', 99, 300, 1);

-- (2) 刪除一個還有書的類別
-- DELETE FROM Genres WHERE Id = 1;

-- ---------- 為什麼要拆成兩張表 ----------

-- 如果類別名稱直接寫在 Books 裡，「程式」要改名成「程式設計」時，
-- 每一本書都要改，漏改一本資料就不一致了。
-- 拆開之後只要改 Genres 的一筆：
UPDATE Genres SET Name = N'程式設計' WHERE Id = 1;

-- ---------- INNER JOIN ----------

-- 拆開的代價：Books 裡只有 GenreId，看不到類別名稱。
SELECT Title, GenreId FROM Books;

-- JOIN 把兩張表接起來。ON 後面寫「怎麼對上」。
SELECT Books.Title, Genres.Name
FROM Books
INNER JOIN Genres ON Books.GenreId = Genres.Id;

-- 表的名字可以取短一點的別名（b 和 g），比較好寫。
SELECT b.Title, g.Name AS GenreName, b.Price
FROM Books AS b
INNER JOIN Genres AS g ON b.GenreId = g.Id
WHERE b.Price > 400
ORDER BY b.Price DESC;

-- ---------- LEFT JOIN ----------

-- 新增一個還沒有任何書的類別
INSERT INTO Genres (Name) VALUES (N'旅遊');

-- 先猜：這兩個查詢的結果差在哪裡？「旅遊」會出現在哪一個？
SELECT g.Name, b.Title
FROM Genres AS g
INNER JOIN Books AS b ON b.GenreId = g.Id;

SELECT g.Name, b.Title
FROM Genres AS g
LEFT JOIN Books AS b ON b.GenreId = g.Id;

-- INNER JOIN：兩邊都對得上才出現。
-- LEFT JOIN：左邊（FROM 後面那張）的每一筆都會出現，右邊對不上的欄位是 NULL。

-- 利用這一點，找出「沒有任何書的類別」：
SELECT g.Name
FROM Genres AS g
LEFT JOIN Books AS b ON b.GenreId = g.Id
WHERE b.Id IS NULL;
