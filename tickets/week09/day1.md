# 第 9 週第 1 天作業：拆出 Service：商品與分類

開始之前，先照範例 [`week09-10-layered`](../../examples/week09-10-layered/README.md) 的「每天看哪裡」做完今天那一列。

作業分四個難度，由上往下做。**簡單和普通都完成，今天才算過關。**
每張作業一個 branch、一個 PR。驗收用的請求都存進 `.http` 檔。

## 簡單（必做）

商品的邏輯從 Controller 搬到 `ProductService`，並定義介面 `IProductService`。`ProductsController` 不再直接使用 `DbContext`。

**驗收**

- [ ] `ProductsController` 裡沒有 `_db`
- [ ] 所有商品的驗收項目重測通過

## 普通（必做）

1. 分類也拆出 Service，在 `Program.cs` 註冊。寫在筆記裡：Controller 的建構式要的是介面，實際拿到的東西是誰決定的？
2. 依賴注入的三種生命週期。寫一個實驗用的小服務，建立時產生一個隨機的識別碼（`Guid`）。分別用 `AddTransient`、`AddScoped`、`AddSingleton` 註冊，寫一支 API 在同一個請求裡取得這個服務兩次，回傳兩個識別碼。每一種各發兩次請求，把結果整理成表：

   | | 同一個請求裡的兩個 | 不同請求之間 |
   | --- | --- | --- |
   | Transient | | |
   | Scoped | | |
   | Singleton | | |

3. 根據實驗回答：`DbContext` 是哪一種？為什麼它不適合另外兩種？你的 Service 應該用哪一種？實驗用的程式做完就移除。

**驗收**

- [ ] 兩個 Controller 都只依賴介面
- [ ] 三種生命週期的表格填完，結果符合你的解釋
- [ ] 你說得出 `DbContext` 用 Scoped 的原因

## 困難（時間夠就要做）

實驗：把 `ProductService` 改成用 `AddSingleton` 註冊，啟動並發幾個請求。記錄發生什麼事，解釋原因，再改回來。查「captive dependency」。

**驗收**

- [ ] 筆記裡有錯誤訊息（或異常現象）和你的解釋

## 挑戰（選做，需要自己查資料）

回到第 1 週第 1 天那幾行「現在不用懂」的程式（`builder`、`builder.Services`、`app`、`app.Run()`）。寫一份 `docs/program-cs-explained.md`，把現在的 `Program.cs` 從第一行解釋到最後一行，寫給三個月前的自己看。

**驗收**

- [ ] 每一段都有解釋，沒有「這行不知道在做什麼」

## 收工前

用自己的話回答：拆之前和拆之後，功能完全一樣。那拆開的好處是什麼？先寫下你現在的想法，下週寫測試時再回來看。
