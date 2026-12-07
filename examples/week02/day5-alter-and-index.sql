-- ============================================================
-- 第 2 週第 5 天：修改資料表結構、NULL、索引
-- ============================================================
USE LibraryDb;
GO

-- ---------- 加欄位 ----------

-- 資料表已經有資料了，新加的 NOT NULL 欄位要給預設值，
-- 不然資料庫不知道既有的那幾筆要填什麼。
-- BIT：只有 0 和 1，用來存是 / 否。
ALTER TABLE Books
ADD IsAvailable BIT NOT NULL CONSTRAINT DF_Books_IsAvailable DEFAULT 1;

-- DATETIME2：日期加時間。SYSDATETIME() 是「現在」。
ALTER TABLE Books
ADD CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Books_CreatedAt DEFAULT SYSDATETIME();
GO

-- 先猜：原本就存在的書，這兩個新欄位的值是什麼？
SELECT Id, Title, IsAvailable, CreatedAt FROM Books;

-- 新增時不寫這兩個欄位，會自動用預設值。
INSERT INTO Books (Title, GenreId, Price, Copies) VALUES (N'環島筆記', 4, 360, 2);

-- ---------- NULL：沒有值 ----------

-- 這個欄位允許沒有值（不是每本書都有 ISBN）。
ALTER TABLE Books ADD Isbn NVARCHAR(20) NULL;
GO

UPDATE Books SET Isbn = N'978-0-00-000001-1' WHERE Id = 1;
UPDATE Books SET Isbn = N'978-0-00-000002-8' WHERE Id = 2;

SELECT Id, Title, Isbn FROM Books;

-- 先猜：下面三個查詢各回傳幾筆？
SELECT Title FROM Books WHERE Isbn = NULL;
SELECT Title FROM Books WHERE Isbn IS NULL;
SELECT Title FROM Books WHERE Isbn <> N'978-0-00-000001-1';

-- NULL 的意思是「不知道」。「不知道」跟任何東西比較，結果都是「不知道」，
-- 所以 = NULL 和 <> 都不會把 NULL 的資料撈出來。要用 IS NULL / IS NOT NULL。

-- ---------- 索引 ----------

-- 資料表像一本沒有目錄的書。找「GenreId = 2 的書」要從頭翻到尾。
-- 索引就是目錄：多花一點空間，換來查詢變快。
CREATE INDEX IX_Books_GenreId ON Books (GenreId);

-- 資料只有幾筆的時候感覺不出差別。資料有幾百萬筆時，有沒有索引可能差到幾千倍。
-- 主鍵（Id）在建立時就自動有索引了，所以用 Id 查詢一直都很快。

-- 看看這張表現在長什麼樣子
EXEC sp_help 'Books';
