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
| `TOPICS.md` | 主題對照表：DI、middleware、鎖、快取這些主題各在哪一天學 |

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

## 第 3 週之後

從第 3 週開始，範例是每一到兩週一個完整的專案。每個範例的 README 有一張「每天看哪裡」的表，告訴你當天要讀哪些檔案、做哪些實驗。

執行第 3 週之後的範例前，照各範例 README 的「第一次執行之前」設定資料庫。

### 第 3 週：API 接上資料庫（EF Core）

範例：[`examples/week03-efcore`](examples/week03-efcore/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [API 連上資料庫](tickets/week03/day1.md) |
| 2 | [用 migration 管理資料庫結構](tickets/week03/day2.md) |
| 3 | [查詢改用 EF Core](tickets/week03/day3.md) |
| 4 | [新增、修改、刪除寫入資料庫](tickets/week03/day4.md) |
| 5 | [分類與關聯](tickets/week03/day5.md) |
| 6 | [修 bug 與整理](tickets/week03/day6.md) |

### 第 4 週：搜尋分頁、Controller（v0.2）

範例：[`examples/week04-controllers`](examples/week04-controllers/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [搜尋與排序](tickets/week04/day1.md) |
| 2 | [分頁](tickets/week04/day2.md) |
| 3 | [DTO 與統一的回應格式](tickets/week04/day3.md) |
| 4 | [變更單：改寫成 Controller（上）](tickets/week04/day4.md) |
| 5 | [變更單：改寫成 Controller（下）](tickets/week04/day5.md) |
| 6 | [關卡 1 與 v0.2](tickets/week04/day6.md) |

### 第 5 週：會員註冊與登入

範例：[`examples/week05-06-auth`](examples/week05-06-auth/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [會員註冊](tickets/week05/day1.md) |
| 2 | [密碼雜湊](tickets/week05/day2.md) |
| 3 | [登入與 JWT](tickets/week05/day3.md) |
| 4 | [需要登入才能使用的 API](tickets/week05/day4.md) |
| 5 | [變更單與登入安全](tickets/week05/day5.md) |
| 6 | [修 bug 與機密管理](tickets/week05/day6.md) |

### 第 6 週：角色與權限（v0.3）

範例：[`examples/week05-06-auth`](examples/week05-06-auth/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [角色](tickets/week06/day1.md) |
| 2 | [管理員才能做的事](tickets/week06/day2.md) |
| 3 | [只能操作自己的資料](tickets/week06/day3.md) |
| 4 | [會員管理](tickets/week06/day4.md) |
| 5 | [變更單：上下架](tickets/week06/day5.md) |
| 6 | [v0.3 整理](tickets/week06/day6.md) |

### 第 7 週：訂單設計與下單

範例：[`examples/week07-08-loans`](examples/week07-08-loans/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [訂單的資料表設計](tickets/week07/day1.md) |
| 2 | [訂單實體與價格快照](tickets/week07/day2.md) |
| 3 | [下單](tickets/week07/day3.md) |
| 4 | [扣庫存與交易](tickets/week07/day4.md) |
| 5 | [查詢訂單](tickets/week07/day5.md) |
| 6 | [修 bug](tickets/week07/day6.md) |

### 第 8 週：訂單狀態與取消（v0.4）

範例：[`examples/week07-08-loans`](examples/week07-08-loans/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [訂單狀態與模擬付款](tickets/week08/day1.md) |
| 2 | [出貨、完成、狀態規則](tickets/week08/day2.md) |
| 3 | [取消訂單與回補庫存](tickets/week08/day3.md) |
| 4 | [管理員的訂單列表與報表](tickets/week08/day4.md) |
| 5 | [變更單：運費](tickets/week08/day5.md) |
| 6 | [關卡 2 與 v0.4](tickets/week08/day6.md) |

### 第 9 週：分層、錯誤處理、快取、logging

範例：[`examples/week09-10-layered`](examples/week09-10-layered/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [拆出 Service：商品與分類](tickets/week09/day1.md) |
| 2 | [拆出 Service：訂單](tickets/week09/day2.md) |
| 3 | [例外與統一的錯誤處理](tickets/week09/day3.md) |
| 4 | [快取：MemoryCache](tickets/week09/day4.md) |
| 5 | [Logging](tickets/week09/day5.md) |
| 6 | [修 bug 與整理](tickets/week09/day6.md) |

### 第 10 週：測試、鎖、冪等（v0.5）

範例：[`examples/week09-10-layered`](examples/week09-10-layered/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [第一個測試](tickets/week10/day1.md) |
| 2 | [測試訂單狀態規則](tickets/week10/day2.md) |
| 3 | [測試 Service](tickets/week10/day3.md) |
| 4 | [資料庫的鎖與超賣](tickets/week10/day4.md) |
| 5 | [解決超賣：三種鎖法](tickets/week10/day5.md) |
| 6 | [重送不重複下單，v0.5](tickets/week10/day6.md) |

### 第 11 週：Docker、Redis、部署、CI（v1.0）

範例：[`examples/week11-deploy`](examples/week11-deploy/README.md)

| 天 | 作業 |
| --- | --- |
| 1 | [Dockerfile](tickets/week11/day1.md) |
| 2 | [docker compose 與 Redis](tickets/week11/day2.md) |
| 3 | [部署上線](tickets/week11/day3.md) |
| 4 | [CI](tickets/week11/day4.md) |
| 5 | [README 與文件](tickets/week11/day5.md) |
| 6 | [關卡 3 與 v1.0](tickets/week11/day6.md) |

### 第 12 週：履歷、面試、投遞

| 天 | 作業 |
| --- | --- |
| 1 | [履歷](tickets/week12/day1.md) |
| 2 | [GitHub 與 demo 影片](tickets/week12/day2.md) |
| 3 | [面試演練：作品](tickets/week12/day3.md) |
| 4 | [面試演練：基礎](tickets/week12/day4.md) |
| 5 | [模擬面試](tickets/week12/day5.md) |
| 6 | [開始投遞](tickets/week12/day6.md) |

## C# 語言專題

12 個專題，各自排在專案第一次用到那個觀念的那一天，當天的作業裡會有連結。總表在 [`tickets/csharp/README.md`](tickets/csharp/README.md)。

## 整合專題：串接第三方 API

3 個專題：讀懂別人的 API 文件、在程式裡呼叫第三方、webhook 與金流測試環境。總表在 [`tickets/integration/README.md`](tickets/integration/README.md)。

## 關卡

| 關卡 | 時間 | 內容 |
| --- | --- | --- |
| 1 | 第 4 週第 6 天 | [gate1.md](gates/gate1.md) |
| 2 | 第 8 週第 6 天 | [gate2.md](gates/gate2.md) |
| 3 | 第 11 週第 6 天 | [gate3.md](gates/gate3.md) |
