# 第 3 週第 1 天作業：API 連上資料庫

開始之前，先照範例 [`week03-efcore`](../../examples/week03-efcore/README.md) 的「每天看哪裡」做完今天那一列。

作業分四個難度，由上往下做。**簡單和普通都完成，今天才算過關。**
每張作業一個 branch、一個 PR。驗收用的請求都存進 `.http` 檔。

## 簡單（必做）

1. 在 `EcommerceApi` 安裝 EF Core 的 SQL Server 套件。
2. 建立 `Category` 和 `Product` 實體，以及 `EcommerceDbContext`，對應第 2 週建好的 `EcommerceDb`。
3. `GET /products` 改成從資料庫讀取。

**驗收**

- [ ] `GET /products` 回傳的是資料庫裡那 200 筆，不是程式裡寫死的清單
- [ ] 用 SQL 改掉某個商品的名稱，不用重啟程式，再呼叫 API 就看得到新名稱

## 普通（必做）

1. 資料庫密碼不可以進 git。把你自己的連線字串放在不會被 commit 的地方（`appsettings.Local.json` 加 `.gitignore`，或自己查 `dotnet user-secrets`）。README 寫清楚別人要怎麼設定。
2. 打開 EF Core 的 SQL log。把 `GET /products` 實際送出的 SQL 貼到筆記，跟你第 2 週手寫的比較。
3. `GET /products/{id}` 也改成讀資料庫。

**驗收**

- [ ] `git status` 和 GitHub 上都看不到你的密碼
- [ ] 筆記裡有兩支 API 各自產生的 SQL
- [ ] 單筆查詢的 SQL 只取一筆（有 `TOP`）

## 困難（時間夠就要做）

1. 把程式裡所有記憶體清單相關的東西移除乾淨（清單、產生編號的方法、做過的 `ProductStore`）。還沒改成資料庫的 API 可以先註解掉，但要列一張清單，這週結束前要全部搬完。
2. 把 SQL Server 的容器停掉再呼叫 API。記錄用戶端看到什麼、終端機看到什麼。這樣的回應適合給使用者看嗎？

**驗收**

- [ ] 專案裡搜尋不到 `List<Product>` 當作資料來源的寫法
- [ ] 筆記裡有資料庫斷線時的現象和你的看法

## 挑戰（選做，需要自己查資料）

新增 `GET /health`：資料庫連得上回 200，連不上回 503，並且在 3 秒內回應，不要讓請求一直卡住。

**驗收**

- [ ] 容器執行中回 200，停掉後回 503
- [ ] 停掉容器時，這支 API 在 3 秒左右回應

## 今天的語言專題

[C# 語言專題 2：修飾詞與封裝](../csharp/02.md)

跟上面的作業一樣分四個難度，簡單和普通必做。它講的是你今天寫的程式背後用到的 C# 觀念。

## 收工前

用自己的話回答：`DbContext` 和 `DbSet` 各是什麼？第 1 週的 `List<Product>` 和現在的 `db.Products` 用起來很像，背後差在哪裡？
