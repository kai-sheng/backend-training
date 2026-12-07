-- ============================================================
-- 第 2 週第 1 天：建立資料庫和資料表
-- 用滑鼠選取一段再按 Cmd + Shift + E，一段一段執行。
-- ============================================================

-- 如果 LibraryDb 已經存在，先整個刪掉，這樣這個檔案可以重複執行。
-- 這一段現在不用懂，知道它是「重來」用的就好。
USE master;
GO
IF DB_ID('LibraryDb') IS NOT NULL
BEGIN
    ALTER DATABASE LibraryDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LibraryDb;
END
GO

-- 建立資料庫。資料庫就像一個資料夾，裡面放很多張資料表。
CREATE DATABASE LibraryDb;
GO

-- 切換到這個資料庫。之後的指令都是對 LibraryDb 做的。
USE LibraryDb;
GO

-- 建立資料表。資料表就像一張有固定欄位的表格。
-- 上週你寫的 Book 類別定義了「一本書有哪些資料」，這裡做的是同一件事。
CREATE TABLE Genres
(
    -- INT：整數。IDENTITY(1,1)：編號從 1 開始，每新增一筆自動加 1。
    -- PRIMARY KEY：主鍵，用來唯一識別每一筆資料，不能重複。
    Id INT IDENTITY(1,1) PRIMARY KEY,

    -- NVARCHAR(50)：最多 50 個字的文字，可以存中文。
    -- NOT NULL：這個欄位一定要有值。
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Books
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,

    -- 這本書屬於哪個類別。存的是 Genres 資料表裡的 Id，不是類別名稱。
    GenreId INT NOT NULL,

    -- DECIMAL(10,2)：總共最多 10 位數，其中小數 2 位。用來存金額。
    Price DECIMAL(10,2) NOT NULL,

    Copies INT NOT NULL
);
GO

-- 新增資料。注意中文字串前面要加 N，否則可能變成問號。
-- 不用寫 Id，資料庫會自動產生。
INSERT INTO Genres (Name)
VALUES (N'程式'), (N'小說'), (N'料理');

INSERT INTO Books (Title, GenreId, Price, Copies)
VALUES
    (N'C# 入門', 1, 580, 3),
    (N'SQL 實戰', 1, 620, 1),
    (N'山中小屋', 2, 320, 5),
    (N'海邊的午後', 2, 280, 0),
    (N'家常菜一百道', 3, 450, 2);
GO

-- 先猜：下面兩個查詢各會回傳幾筆？Books 的 Id 會是多少？
SELECT * FROM Genres;
SELECT * FROM Books;

-- 先猜：下面這三段各會發生什麼事？一次執行一段，讀錯誤訊息。

-- (1) 少給一個必填的欄位
-- INSERT INTO Books (Title, GenreId, Price) VALUES (N'少了館藏數量', 1, 300);

-- (2) 型別不對
-- INSERT INTO Books (Title, GenreId, Price, Copies) VALUES (N'價格是文字', 1, N'很貴', 1);

-- (3) 類別編號 99 不存在
-- INSERT INTO Books (Title, GenreId, Price, Copies) VALUES (N'不存在的類別', 99, 300, 1);

-- 第 (3) 段居然成功了。資料庫現在不知道 GenreId 應該對應到 Genres，
-- 所以什麼數字都收。第 3 天會解決這個問題。先把這筆錯的資料刪掉：
-- DELETE FROM Books WHERE GenreId = 99;
