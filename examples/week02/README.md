# 第 2 週範例：書籍資料庫

這週不寫 C#，全部在資料庫裡做。範例用的是書籍資料庫 `LibraryDb`，你的作業用的是電商資料庫 `EcommerceDb`。

## 需要安裝的工具

照 [`setup/mac.md`](../../setup/mac.md) 的「第 2 週之前」那一段，裝好 Docker、SQL Server 和 VS Code 的 SQL Server 擴充套件，並確認連得上。

## 怎麼執行

1. 確認 SQL Server 的容器有在執行（每次重開機之後要執行 `docker start sqlserver`）。
2. 用 VS Code 開啟當天的 `.sql` 檔，第一次執行時選擇你建立的連線。
3. 不要一次全部執行。用滑鼠選取一段，按 `Cmd + Shift + E` 只執行選取的部分，看結果，再選下一段。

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
