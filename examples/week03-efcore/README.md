# 第 3 週範例：API 接上資料庫

書籍 API 改成讀寫真正的資料庫。程式關掉再開，資料還在。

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
| 1 | `Data/LibraryDbContext.cs`、`appsettings.json`、`Program.cs` 最前面 | 把連線字串的密碼改錯，執行後會在哪一步出錯？錯誤訊息怎麼說？ |
| 2 | 你自己產生的 `Migrations` 資料夾 | 在 `Book` 加一個屬性，執行 `dotnet ef migrations add AddSomething`，新的檔案裡有什麼？ |
| 3 | `GET /books`、`GET /books/{id}` | 發請求之前先猜 SQL 長什麼樣子，再看終端機印出來的。有帶和沒帶 `genreId` 的 SQL 差在哪？ |
| 4 | `POST`、`PUT`、`DELETE` | 把 `SaveChangesAsync` 那行註解掉再新增一本書，回應是什麼？資料庫裡有嗎？ |
| 5 | `GET /genres`、`Models` 裡的導覽屬性 | 把 `GET /books/{id}` 的 `Include` 拿掉會怎樣？ |
| 6 | 整個 `Program.cs` | 把某一個 `await` 拿掉，編譯器或執行結果有什麼變化？ |
