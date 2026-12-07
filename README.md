# 後端培訓教材

12 週從零開始，做出一個電商訂單系統的後端 API。

這個 repo 是教材，只用來讀和執行。你自己寫的程式放在另一個 repo：`ecommerce-order-api`。

## 這裡有什麼

| 資料夾 | 內容 |
| --- | --- |
| `examples/` | 範例程式。題目是「書籍管理」，每天一個可以直接執行的專案 |
| `tickets/` | 每天的作業。題目是「電商商品」，分簡單、普通、困難、挑戰四個難度 |
| `bugs/` | bug 單：有問題的程式和錯誤回報，你要找出原因並修好 |
| `tutor/` | AI 家教的設定指令、PR 說明範本 |

範例和作業故意用不同的題目。範例讓你看懂做法，作業要你自己把做法搬到另一個題目上。

## 怎麼開啟

用 VS Code 的「檔案 → 開啟資料夾」開啟整個 `backend-training` 資料夾。左邊的檔案總管會看到 `examples`、`tickets` 這些資料夾。

安裝 C# Dev Kit 之後，左邊下方還會多一個 Solution Explorer，裡面的範例依週次和天數排好，專案名稱就是第幾週第幾天，例如 `Week01.Day3.GetById`。

每個範例資料夾裡的 README 都寫了怎麼執行。

## 每天怎麼用

1. 打開當天的範例專案（例如 `Week01.Day3.GetById`，資料夾是 `examples/week01/day3-get-by-id/`），照裡面 README 的問題做：先猜、再執行、再改改看。
2. 有看不懂的地方問 AI 家教，直到能用自己的話解釋範例的每一行。
3. 打開當天的作業（例如 `tickets/week01/day3.md`），在你自己的專案裡完成它。
4. 照驗收項目一項一項測，全部通過才算完成。

## 作業的四個難度

| 難度 | 規則 |
| --- | --- |
| 簡單 | 必做。把範例的做法搬到電商商品上 |
| 普通 | 必做。同一個觀念的變化和延伸。簡單和普通都完成，當天才算過關 |
| 困難 | 時間夠就要做。需要把幾個觀念組合起來，或是處理更多例外情況 |
| 挑戰 | 選做。會用到還沒教的東西，需要自己查資料，AI 家教只能給方向 |

後面幾天的作業只會用到前面簡單和普通的成果。困難和挑戰沒做完不會卡住進度，可以留到週末補。
5. 收工前寫三行筆記：今天學了什麼、哪裡卡住、怎麼解決的。

## 規則

- 程式一律自己打，不要複製貼上。
- 需求單的程式不能請 AI 代寫。AI 可以講解觀念、帶你讀錯誤訊息、給提示。
- 卡住超過 30 分鐘就把問題記下來，先問 AI，還是不行再問指導者。
- 看到紅色的錯誤訊息是正常的。先讀它，裡面通常寫了哪一行、什麼原因。

## 需要安裝的工具

第一次使用前，照 [`setup/mac.md`](setup/mac.md) 把環境裝好。第 1 週需要 VS Code、.NET SDK 和兩個擴充套件；第 2 週開始前再裝 Docker 和 SQL Server。

## 第 1 週

| 天 | 範例 | 作業 |
| --- | --- | --- |
| 1 | [day1-hello-api](examples/week01/day1-hello-api/) | [建立專案與第一批 API](tickets/week01/day1.md) |
| 2 | [day2-class-and-list](examples/week01/day2-class-and-list/) | [Product 類別與商品清單](tickets/week01/day2.md) |
| 3 | [day3-get-by-id](examples/week01/day3-get-by-id/) | [查詢單筆商品與條件判斷](tickets/week01/day3.md) |
| 4 | [day4-filter](examples/week01/day4-filter/) | [篩選、搜尋、排序](tickets/week01/day4.md) |
| 5 | [day5-post-validation](examples/week01/day5-post-validation/) | [新增商品與驗證](tickets/week01/day5.md) |
| 6 | [day6-put-delete](examples/week01/day6-put-delete/) | [修改、刪除、整理、上傳 GitHub](tickets/week01/day6.md) |

## 第 2 週

這週不寫 C#，全部在 SQL Server 裡做。先看 [第 2 週範例的說明](examples/week02/README.md)。

| 天 | 範例 | 作業 |
| --- | --- | --- |
| 1 | [day1-create-tables.sql](examples/week02/day1-create-tables.sql) | [建立電商資料庫](tickets/week02/day1.md) |
| 2 | [day2-crud.sql](examples/week02/day2-crud.sql) | [查詢、新增、修改、刪除](tickets/week02/day2.md) |
| 3 | [day3-join.sql](examples/week02/day3-join.sql) | [外鍵與 JOIN](tickets/week02/day3.md) |
| 4 | [day4-group-by.sql](examples/week02/day4-group-by.sql) | [統計與報表](tickets/week02/day4.md) |
| 5 | [day5-alter-and-index.sql](examples/week02/day5-alter-and-index.sql) | [假資料、結構變更、索引](tickets/week02/day5.md) |
| 6 | [day6-common-mistakes.sql](examples/week02/day6-common-mistakes.sql) | [修 bug 與安全習慣](tickets/week02/day6.md) |
