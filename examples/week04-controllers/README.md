# 第 4 週範例：Controller、DTO、搜尋分頁

功能跟上週一樣，但是 API 從 `Program.cs` 搬到 `Controllers`，並加上搜尋、排序、分頁。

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

| 天 | 看哪些檔案 | 先猜、再試 |
| --- | --- | --- |
| 1 | `BooksController.GetAll` 的搜尋和排序 | `keyword=入門` 產生的 SQL 用了什麼來比對文字？ |
| 2 | `GetAll` 的分頁、`Dtos/PagedResult.cs` | 一個分頁請求送了幾次 SQL？各是什麼？`page=100` 會回傳什麼？ |
| 3 | `Dtos/Responses.cs`、每個 API 的 `Select` | 把 `GetById` 改成直接回傳 `Book` 物件（加上 Include），JSON 多了什麼？有什麼風險？ |
| 4–5 | 拿上週的 `Program.cs` 對照 `Controllers` 和這週的 `Program.cs` | 同一支 API 在兩種寫法裡，哪些地方一樣、哪些地方換了寫法？ |
