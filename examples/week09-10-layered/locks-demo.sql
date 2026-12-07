-- ============================================================
-- 資料庫的鎖：實驗腳本
--
-- 需要開「兩個」查詢視窗，都連到 LibraryApiDb。下面標示 A 的在第一個視窗執行，
-- 標示 B 的在第二個視窗執行。一次只選取一小段執行，照編號的順序來。
-- 每一步都先猜會發生什麼事，再執行。
-- ============================================================

-- 準備：把編號 1 的書館藏設成 1
UPDATE Books SET Copies = 1 WHERE Id = 1;


-- ------------------------------------------------------------
-- 實驗一：寫入會擋住別人
-- ------------------------------------------------------------

-- A-1：開始交易，改一筆資料，但是先不要結束交易
BEGIN TRANSACTION;
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1;

-- B-1：另一個視窗也想改同一筆。先猜：會成功、失敗，還是卡住？
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1;

-- B 卡住了。A 改了那一列但還沒結束交易，資料庫在那一列上了「排他鎖」，別人要改就得等。
-- B-2：先猜，B 改別的書（Id = 2）會不會卡住？取消 B-1 之後試試看。

-- A-2：結束交易。回去看 B 視窗發生了什麼事。
COMMIT;

-- 先猜：現在 Copies 是多少？
SELECT Id, Title, Copies FROM Books WHERE Id = 1;
-- 把館藏設回 1，繼續下一個實驗
UPDATE Books SET Copies = 1 WHERE Id = 1;


-- ------------------------------------------------------------
-- 實驗二：超借是怎麼發生的（先讀、再判斷、再寫）
-- ------------------------------------------------------------
-- 程式的邏輯是：讀出館藏 → 判斷夠不夠 → 夠的話扣掉。

-- A-1
BEGIN TRANSACTION;
SELECT Copies FROM Books WHERE Id = 1;      -- A 看到 1，判斷「夠」

-- B-1
BEGIN TRANSACTION;
SELECT Copies FROM Books WHERE Id = 1;      -- B 也看到 1，也判斷「夠」

-- A-2
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1;
COMMIT;

-- B-2
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1;
COMMIT;

-- 先猜：Copies 現在是多少？
SELECT Id, Title, Copies FROM Books WHERE Id = 1;
-- 兩個人都借到了最後一本。讀的時候沒有上鎖，所以兩邊都讀到 1。
UPDATE Books SET Copies = 1 WHERE Id = 1;


-- ------------------------------------------------------------
-- 實驗三：悲觀鎖。讀的時候就先把那一列鎖起來
-- ------------------------------------------------------------
-- UPDLOCK：我讀這一列是為了等一下要改它，請先幫我鎖住，別人不能同時用 UPDLOCK 讀它。

-- A-1
BEGIN TRANSACTION;
SELECT Copies FROM Books WITH (UPDLOCK, ROWLOCK) WHERE Id = 1;

-- B-1：先猜，這一行會怎樣？
BEGIN TRANSACTION;
SELECT Copies FROM Books WITH (UPDLOCK, ROWLOCK) WHERE Id = 1;

-- A-2
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1;
COMMIT;

-- 回去看 B 視窗：它現在讀到的 Copies 是多少？依照程式的邏輯，它該不該扣？
-- B-2
ROLLBACK;

UPDATE Books SET Copies = 1 WHERE Id = 1;


-- ------------------------------------------------------------
-- 實驗四：條件式更新。把「判斷」和「扣除」合成同一句
-- ------------------------------------------------------------
-- 不先讀。直接說「館藏夠的話才扣」，然後看有沒有改到資料。

-- A-1
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1 AND Copies >= 1;
SELECT @@ROWCOUNT AS AffectedRows;     -- 1：借到了

-- B-1
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1 AND Copies >= 1;
SELECT @@ROWCOUNT AS AffectedRows;     -- 0：沒借到

UPDATE Books SET Copies = 1 WHERE Id = 1;


-- ------------------------------------------------------------
-- 實驗五：樂觀鎖。不上鎖，寫入的時候檢查「有沒有人動過」
-- ------------------------------------------------------------
-- RowVersion 欄位在每次更新時會自動變成新的值。

-- A-1：讀出資料和它的版本
SELECT Copies, RowVersion FROM Books WHERE Id = 1;

-- B-1：有人先改了這一列，版本變了
UPDATE Books SET Copies = Copies - 1 WHERE Id = 1;

-- A-2：把下面的 0x... 換成 A-1 讀到的 RowVersion，再執行。先猜會改到幾筆？
-- UPDATE Books SET Copies = 0 WHERE Id = 1 AND RowVersion = 0x00000000000007D1;
-- SELECT @@ROWCOUNT AS AffectedRows;

-- 0 筆。EF Core 的樂觀鎖就是這樣做的：UPDATE 的 WHERE 帶上原本的版本，
-- 影響 0 筆就丟出 DbUpdateConcurrencyException。打開 SQL log 看借書時送出的 UPDATE，會看到這個條件。

UPDATE Books SET Copies = 1 WHERE Id = 1;


-- ------------------------------------------------------------
-- 實驗六：死結。兩邊互相等對方
-- ------------------------------------------------------------

-- A-1
BEGIN TRANSACTION;
UPDATE Books SET Copies = Copies WHERE Id = 1;

-- B-1
BEGIN TRANSACTION;
UPDATE Books SET Copies = Copies WHERE Id = 2;

-- A-2：A 要改 2，但是 2 被 B 鎖住，A 開始等
UPDATE Books SET Copies = Copies WHERE Id = 2;

-- B-2：B 要改 1，但是 1 被 A 鎖住。先猜：會永遠等下去嗎？
UPDATE Books SET Copies = Copies WHERE Id = 1;

-- 資料庫發現兩邊互等，會挑一邊強制取消（錯誤 1205），讓另一邊繼續。
-- 把兩個視窗剩下的交易都結束：
-- ROLLBACK;

-- 想一想：如果兩邊都「先改編號小的、再改編號大的」，還會死結嗎？


-- ------------------------------------------------------------
-- 實驗七：隔離等級。別人還沒 COMMIT 的資料，我讀不讀得到
-- ------------------------------------------------------------

-- A-1
BEGIN TRANSACTION;
UPDATE Books SET Price = 9999 WHERE Id = 1;

-- B-1：預設的隔離等級（READ COMMITTED）。先猜：讀得到 9999 嗎？還是會卡住？
SELECT Price FROM Books WHERE Id = 1;

-- B-2：取消 B-1，改用 READ UNCOMMITTED 再讀一次
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
SELECT Price FROM Books WHERE Id = 1;
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

-- A-2：A 反悔了
ROLLBACK;

-- B 剛才讀到的 9999 從來沒有真的存在過，這叫做「髒讀」。
