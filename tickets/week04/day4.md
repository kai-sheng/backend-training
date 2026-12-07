# 第 4 週第 4 天作業：變更單：改寫成 Controller（上）

開始之前，先照範例 [`week04-controllers`](../../examples/week04-controllers/README.md) 的「每天看哪裡」做完今天那一列。

作業分四個難度，由上往下做。**簡單和普通都完成，今天才算過關。**
每張作業一個 branch、一個 PR。驗收用的請求都存進 `.http` 檔。

## 簡單（必做）

架構決議：專案改用 Controller。

1. `Program.cs` 啟用 Controller。
2. 建立 `ProductsController`，先搬兩支查詢：列表和單筆。
3. 搬過去的 API 從 `Program.cs` 刪掉。

**驗收**

- [ ] 兩支 API 的網址、參數、回應跟搬之前完全一樣
- [ ] `Program.cs` 裡已經沒有這兩支

## 普通（必做）

1. 商品其餘的 API 全部搬進 `ProductsController`。
2. 第 1 週的練習用 API（`/hello`、`/cart/preview`、`/cart/discount`、`/shop`）從專案移除。
3. 所有商品相關的 `.http` 驗收重測。
4. 參數綁定（model binding）。整理一張表放進筆記：一個請求的資料可以來自網址路徑、查詢字串、內容（body）、標頭四個地方。從你的 Controller 各找一個例子，寫出框架是怎麼決定「這個參數要從哪裡拿」的。然後實驗三件事：
   - 路徑上的編號傳了文字（`/products/abc`）
   - 查詢字串的數字傳了文字（`?minPrice=abc`）
   - body 少了一個欄位

   各得到什麼回應？是誰回的？

**驗收**

- [ ] `Program.cs` 裡沒有任何商品的 API
- [ ] 練習用的 API 都回 404
- [ ] 驗收項目全部通過
- [ ] 筆記裡有四種來源的對照表和三個實驗的結果

## 困難（時間夠就要做）

1. 每個方法的回傳型別用 `ActionResult<T>`，新增成功用 `CreatedAtAction`，回應要有 `Location` 標頭。
2. 改寫時，哪些行為是 `[ApiController]` 自動幫你做的？列出至少三項，各自實驗證明。

**驗收**

- [ ] 新增成功的回應有 `Location` 標頭，指向新商品的網址
- [ ] 筆記裡有三項自動行為和你的實驗

## 挑戰（選做，需要自己查資料）

所有 API 的網址加上版本前綴 `/api/v1`，只在一個地方設定，不要每個 Controller 各寫一次。`.http` 檔全部更新。

**驗收**

- [ ] 舊網址回 404，新網址正常
- [ ] 前綴只定義在一個地方

## 收工前

用自己的話回答：同一支 API，Minimal API 和 Controller 兩種寫法各有什麼好處？
