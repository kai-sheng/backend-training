# 第 2 週範例：書籍資料庫

這週不寫 C#，全部在資料庫裡做。範例用的是書籍資料庫 `LibraryDb`，你的作業用的是電商資料庫 `EcommerceDb`。

## 需要安裝的工具

- SQL Server（Developer 版或 Express 版，都是免費的）
- SQL Server Management Studio（SSMS），用來連線和執行 SQL

## 怎麼執行

1. 打開 SSMS，連線到你電腦上的 SQL Server。
2. 用 SSMS 開啟當天的 `.sql` 檔。
3. 不要一次全部執行。用滑鼠選取一段，按 F5 只執行選取的部分，看結果，再選下一段。

範例要照天數的順序執行，後面的檔案會用到前面建立的東西。想重來的時候，重新執行 `day1-create-tables.sql`，它會把 `LibraryDb` 整個刪掉重建，然後再依序執行到你要的那一天。

## 每天的範例

| 天 | 檔案 | 內容 |
| --- | --- | --- |
| 1 | `day1-create-tables.sql` | 建立資料庫和資料表、新增資料 |
| 2 | `day2-crud.sql` | 查詢、新增、修改、刪除 |
| 3 | `day3-join.sql` | 外鍵、INNER JOIN、LEFT JOIN |
| 4 | `day4-group-by.sql` | 統計和報表 |
| 5 | `day5-alter-and-index.sql` | 修改資料表結構、NULL、索引 |
| 6 | `day6-common-mistakes.sql` | 常見錯誤和安全習慣 |

每個檔案裡都有標示「先猜」的問題。先寫下你的猜測，再執行那一段。
