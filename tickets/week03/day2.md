# 第 3 週第 2 天作業：用 migration 管理資料庫結構

開始之前，先照範例 [`week03-efcore`](../../examples/week03-efcore/README.md) 的「每天看哪裡」做完今天那一列。

作業分四個難度，由上往下做。**簡單和普通都完成，今天才算過關。**
每張作業一個 branch、一個 PR。驗收用的請求都存進 `.http` 檔。

## 簡單（必做）

從今天起，資料庫的結構交給 migration 管理，不再手寫 `CREATE TABLE`。

1. 確認第 2 週的 SQL 腳本都在 repo 的 `database/` 裡（之後當作歷史紀錄保留）。
2. 在 `OnModelCreating` 補上欄位長度、金額型別，還有 `IsActive`、`CreatedAt` 的資料庫預設值，讓產生出來的資料表跟第 2 週的一樣。
3. 刪掉舊的 `EcommerceDb`，用 `dotnet ef migrations add InitialCreate` 和 `dotnet ef database update` 重建。
4. 重新執行假資料腳本，匯入 200 筆。

**驗收**

- [ ] `Migrations` 資料夾有 commit 進 repo
- [ ] 新資料庫的資料表、欄位型別、長度跟第 2 週的一樣（用 SQL 或工具檢查）
- [ ] 200 筆商品匯入成功，API 讀得到

## 普通（必做）

變更單：商品要記錄品牌。

1. `Product` 加上 `Brand`（最多 50 個字，可以沒有值），用 migration 更新資料庫。
2. 套用之前，先用 `dotnet ef migrations script` 看它會執行什麼 SQL，貼到 PR 說明裡。
3. 讀懂 migration 檔裡的 `Up` 和 `Down` 各在做什麼。

**驗收**

- [ ] 原有的 200 筆資料還在，`Brand` 都是 NULL
- [ ] PR 說明裡有 migration 產生的 SQL
- [ ] 你說得出 `Down` 是什麼時候會用到

## 困難（時間夠就要做）

1. 回滾：把資料庫退回到加 `Brand` 之前，再用 `migrations remove` 移除那個 migration，然後重新做一次。記下每一步的指令。
2. 第 2 週用 `CHECK` 和 `UNIQUE` 做的限制（價格大於 0、庫存不為負、分類名稱不重複），用 EF Core 的設定加回來，產生一個新的 migration。

**驗收**

- [ ] 筆記裡有回滾的完整指令和每一步之後資料庫的狀態
- [ ] 用 SQL 新增一筆價格是 0 的商品會被資料庫擋下來

## 挑戰（選做，需要自己查資料）

商品要有「貨號」（`Sku`）：必填、不可重複。問題是資料表裡已經有 200 筆沒有貨號的商品。

寫一個 migration，在加欄位的同時幫既有的每一筆產生貨號（例如 `P00001`），最後才加上必填和唯一的限制。

**驗收**

- [ ] 套用後 200 筆都有不重複的貨號
- [ ] 在全新的空資料庫從頭套用所有 migration 也不會失敗

## 收工前

用自己的話回答：migration 解決了什麼問題？如果兩個工程師各自改了資料表，沒有 migration 會怎樣？
