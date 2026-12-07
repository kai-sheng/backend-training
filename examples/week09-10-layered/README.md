# 第 9–10 週範例：分層、錯誤處理、測試、樂觀鎖、冪等

功能跟第 7–8 週一樣，改的是程式的結構。請把兩個版本的 `LoansController.cs` 並排著看。

這個資料夾有兩個專案：

| 專案 | 內容 |
| --- | --- |
| `LibraryApi/` | API 本體 |
| `LibraryApi.Tests/` | 測試 |

為了控制範例的篇幅，只有借閱的部分拆出了 Service。書籍、類別、會員的 Controller 還是直接用 DbContext。你的作業要把商品和訂單都拆開。

## 第一次執行之前

1. 確認 SQL Server 的容器有在執行（`docker start sqlserver`）。
2. 把 `appsettings.json` 複製一份，改名成 `appsettings.Local.json`，把裡面連線字串的密碼換成你的 SQL Server 密碼。`appsettings.json` 本身不要改。
3. 安裝 EF Core 的指令工具（整台電腦只要裝一次）：

   ```
   dotnet tool install --global dotnet-ef
   ```

4. 在 `LibraryApi` 資料夾開終端機，建立資料庫：

   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

   第一行會產生一個 `Migrations` 資料夾，打開裡面的檔案看看，它跟你第 2 週手寫的 `CREATE TABLE` 是同一件事。
   第二行才真的去資料庫建立資料表。

5. `dotnet run`，然後用 `requests.http` 發請求。

終端機會印出 EF Core 實際執行的 SQL。每發一個請求，都去看它產生了什麼 SQL。

## 執行測試

在 `LibraryApi.Tests` 資料夾開終端機：

```
dotnet test
```

測試用的是放在記憶體裡的假資料庫，不需要 SQL Server。

## 三種防止超借的做法

範例的程式用的是第一種。另外兩種的寫法列在這裡，`locks-demo.sql` 有三種做法在資料庫裡實際發生的事。

**1. 樂觀鎖（範例採用）**：不上鎖，存檔時檢查版本。有人先改過就失敗，由呼叫的人決定要不要重試。

```csharp
// Book 加上 [Timestamp] public byte[] RowVersion，其餘照常寫。
book.Copies -= quantity;
await _db.SaveChangesAsync();   // 版本對不上會丟出 DbUpdateConcurrencyException
```

**2. 條件式更新**：把「夠不夠」的判斷和扣除合成同一句 SQL，看有沒有改到資料。

```csharp
int affected = await _db.Books
    .Where(b => b.Id == bookId && b.Copies >= quantity)
    .ExecuteUpdateAsync(s => s.SetProperty(b => b.Copies, b => b.Copies - quantity));

if (affected == 0)
{
    throw new BusinessRuleException("館藏不足");
}
```

**3. 悲觀鎖**：在交易裡，讀的時候就先把那一列鎖住，其他人要等你做完。

```csharp
await using var transaction = await _db.Database.BeginTransactionAsync();

Book book = await _db.Books
    .FromSql($"SELECT * FROM Books WITH (UPDLOCK, ROWLOCK) WHERE Id = {bookId}")
    .SingleAsync();

if (book.Copies < quantity)
{
    throw new BusinessRuleException("館藏不足");
}

book.Copies -= quantity;
await _db.SaveChangesAsync();
await transaction.CommitAsync();
```

| | 樂觀鎖 | 條件式更新 | 悲觀鎖 |
| --- | --- | --- | --- |
| 會不會讓別人等 | 不會 | 幾乎不會 | 會 |
| 衝突時 | 後到的人失敗，要重試 | 後到的人得到「不足」 | 後到的人排隊 |
| 適合 | 衝突不常發生 | 單純的數量加減 | 衝突很頻繁、重試成本高 |
| 要注意 | 熱門商品會有大量重試 | 邏輯複雜時寫不成一句 | 鎖太久會拖慢系統，順序不一致會死結 |

## 每天看哪裡

| 週 / 天 | 看哪些檔案 | 先猜、再試 |
| --- | --- | --- |
| 9 / 1–2 | `Services/LoanService.cs`、`Controllers/LoansController.cs`、`Program.cs` 裡的 `AddScoped` | Controller 的建構式要的是 `ILoanService`，實際拿到的是什麼？把 `AddScoped` 那行註解掉，什麼時候會出錯？ |
| 9 / 3 | `Exceptions/Exceptions.cs`、`Middleware/ExceptionHandlingMiddleware.cs` | Service 丟出 `NotFoundException` 之後，是誰、在哪一行把它變成 404？在 Service 裡故意寫一行 `throw new Exception("測試")`，用戶端看到什麼？終端機看到什麼？ |
| 9 / 3 | `LoanService.CreateAsync` 的兩個步驟 | 為什麼要先全部檢查完才開始扣館藏？ |
| 9 / 4 | `Controllers/GenresController.cs`、`Program.cs` 的 `AddMemoryCache` | 連續呼叫兩次 `GET /genres`，看終端機：第二次有送 SQL 嗎？館員新增一本書之後，類別的書籍數量什麼時候才會更新？這是問題嗎，怎麼修？ |
| 9 / 5 | Service 裡的 `_logger` | 發一個成功和一個失敗的請求，終端機各印出什麼？log 裡為什麼用 `{LoanId}` 而不是直接把數字接進字串？ |
| 10 / 1–2 | `LibraryApi.Tests/LoanRulesTests.cs`、`Services/LoanRules.cs` | 把 `CanTransition` 裡的某一行規則刪掉，執行 `dotnet test`，哪些測試會失敗？ |
| 10 / 3 | `LibraryApi.Tests/LoanServiceTests.cs` | 把 `CreateAsync` 的兩個步驟合成一個迴圈（邊檢查邊扣），哪個測試會失敗？為什麼？ |
| 10 / 4 | `locks-demo.sql` 的實驗一、二、六、七 | 照腳本用兩個查詢視窗操作，每一步先猜再執行。 |
| 10 / 5 | `locks-demo.sql` 的實驗三、四、五；`Models/Book.cs` 的 `RowVersion`；下面「三種防止超借的做法」 | 在 `SaveChangesAsync` 前設中斷點停住，用 SQL 直接改那本書的館藏，再繼續執行。會發生什麼？看 SQL log 裡那條 `UPDATE` 的 `WHERE`。 |
| 10 / 6 | `CreateAsync` 開頭、`Models/Loan.cs` 的 `IdempotencyKey`、`LibraryDbContext` 裡的唯一索引 | 程式已經先查過了，為什麼資料庫還要再加唯一索引？ |
