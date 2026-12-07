# 第 7–8 週範例：借閱單

會員可以一次借多本書。申請時扣館藏，館藏不足整張失敗；狀態依序是已申請、已取書、已歸還；還沒取書可以取消，取消和歸還都會把館藏加回去。

這個流程對應你作業裡的訂單：借閱單是訂單，館藏是庫存，押金是金額。

## 第一次執行之前

1. 確認 SQL Server 的容器有在執行（`docker start sqlserver`）。
2. 把 `appsettings.json` 複製一份，改名成 `appsettings.Local.json`，把裡面連線字串的密碼換成你的 SQL Server 密碼。`appsettings.json` 本身不要改。
3. 安裝 EF Core 的指令工具（整台電腦只要裝一次）：

   ```
   dotnet tool install --global dotnet-ef
   ```

4. 在這個專案的資料夾開終端機，建立資料庫：

   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

   第一行會產生一個 `Migrations` 資料夾，打開裡面的檔案看看，它跟你第 2 週手寫的 `CREATE TABLE` 是同一件事。
   第二行才真的去資料庫建立資料表。

5. `dotnet run`，然後用 `requests.http` 發請求。

終端機會印出 EF Core 實際執行的 SQL。每發一個請求，都去看它產生了什麼 SQL。

## 每天看哪裡

| 週 / 天 | 看哪些檔案 | 先猜、再試 |
| --- | --- | --- |
| 7 / 1 | `Models/Loan.cs` | 為什麼需要 `LoanItem` 這張表？只在 `Loan` 上放一個 `BookId` 會有什麼問題？ |
| 7 / 2 | `LoanItem` 的 `BookTitle`、`UnitPrice` | 借了之後把那本書改價，借閱單上的押金會變嗎？實際做一次，去資料表裡看。 |
| 7 / 3 | `LoansController.Create` | 用戶端如果在請求裡多塞一個 `unitPrice: 1`，會被採用嗎？為什麼？ |
| 7 / 4 | `Create` 裡的交易 | 第二個「館藏不足」的請求：編號 1 的館藏有沒有被扣？把 `BeginTransactionAsync` 和 `CommitAsync` 拿掉，再把 `SaveChangesAsync` 移到迴圈裡，重做一次，結果有什麼不同？ |
| 7 / 5 | `GetAll`、`GetById` | 會員 A 查會員 B 的借閱單，為什麼回 404 而不是 403？ |
| 8 / 1–2 | `PickUp`、`Return` 的狀態檢查 | 同一張單連續取書兩次，第二次得到什麼？ |
| 8 / 3 | `Cancel`、`RestoreCopiesAsync` | 取消之後館藏有沒有加回去？如果「加回館藏」和「改狀態」分成兩次存檔，中間當機會怎樣？ |
| 8 / 5 | 整個 Controller | 狀態的規則散在幾個地方？如果要加一個新狀態「逾期」，要改哪些地方？ |
