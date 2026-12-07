# 第 3 週第 3 天作業：查詢改用 EF Core

開始之前，先照範例 [`week03-efcore`](../../examples/week03-efcore/README.md) 的「每天看哪裡」做完今天那一列。

作業分四個難度，由上往下做。**簡單和普通都完成，今天才算過關。**
每張作業一個 branch、一個 PR。驗收用的請求都存進 `.http` 檔。

## 簡單（必做）

第 1 週的篩選（分類、價格區間、有庫存）改成用 EF Core 查資料庫，並使用 `async` / `await`。未上架的商品不回傳。

**驗收**

- [ ] 每個請求只送出一條 SQL，篩選條件都在 SQL 的 `WHERE` 裡
- [ ] 結果跟第 2 週你手寫的篩選 SQL 一樣

## 普通（必做）

1. 商品回應帶出分類名稱。
2. `/products/stats` 和 `/categories`（含各分類商品數）改成 EF Core。
3. 這三支 API 產生的 SQL，各自跟第 2 週手寫的版本對照，把差異記下來。
4. `IQueryable<T>` 和 `IEnumerable<T>` 的實驗。同一個篩選寫兩種版本：
   - 版本 A：先 `ToListAsync()` 把全部商品拿回來，再用 `Where` 篩選。
   - 版本 B：先 `Where`，最後才 `ToListAsync()`。

   兩種的結果一樣。記錄各自送出的 SQL、從資料庫拿回幾筆。在兩個版本裡，`Where` 前面那個東西的型別各是什麼？如果商品有一百萬筆，各會發生什麼事？

**驗收**

- [ ] 回應裡有 `categoryName`
- [ ] 統計數字跟第 2 週的 SQL 報表一致
- [ ] 筆記裡有三組 SQL 的對照
- [ ] 筆記裡用自己的話說明 `IQueryable<T>` 和 `IEnumerable<T>` 的差別，並附上兩個版本的 SQL
- [ ] 專案裡沒有「先全部撈回來再篩選」的寫法

## 困難（時間夠就要做）

延遲執行。下面三種寫法，各在哪一行才真的送出 SQL？各送幾次？先猜，再看 SQL log 驗證。

1. 組好一個 `IQueryable` 之後，用 `foreach` 跑它兩次。
2. 先 `ToListAsync()` 存成清單，再用 `foreach` 跑清單兩次。
3. 對同一個 `IQueryable` 先呼叫 `CountAsync()`，再呼叫 `ToListAsync()`。

另外：把一個方法的回傳型別從 `IQueryable<Product>` 改成 `IEnumerable<Product>`，呼叫的人在後面再接 `Where`，SQL 會有什麼不同？

**驗收**

- [ ] 筆記裡有三種寫法各自送出的 SQL 次數
- [ ] 你說得出什麼是「延遲執行」

## 挑戰（選做，需要自己查資料）

用 EF Core 寫出第 2 週第 4 天的困難報表：每個分類最貴的商品、價格區間分布。
LINQ 寫不出來或產生的 SQL 很糟的話，改用原生 SQL（查 `FromSql` 或 `SqlQuery`）。

**驗收**

- [ ] 兩份報表的結果跟第 2 週的一致
- [ ] PR 說明裡寫出你每一份選 LINQ 還是原生 SQL，以及原因

## 收工前

用自己的話回答：`await` 在等什麼？查詢是在哪一行才真的送到資料庫？
