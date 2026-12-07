# 第 5–6 週範例：註冊、登入、角色權限

加入會員。會員可以註冊和登入，登入後拿到 JWT。只有館員可以新增、修改、刪除書籍。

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

範例資料內建一個館員帳號：`librarian@example.com`，密碼 `Librarian123`。

`appsettings.json` 裡的 `Jwt:Key` 是簽 token 用的金鑰。這裡直接寫在檔案裡是為了讓範例能直接跑，你自己的專案不可以把金鑰和密碼 commit 進去（第 5 週的作業會處理）。

## 每天看哪裡

| 週 / 天 | 看哪些檔案 | 先猜、再試 |
| --- | --- | --- |
| 5 / 1 | `Models/User.cs`、`AuthController.Register`、`Dtos/AuthDtos.cs` | 密碼只給 3 個字，是哪一段程式擋下來的？在 `Register` 裡設中斷點，會進去嗎？ |
| 5 / 2 | `Register` 裡的雜湊 | 用同一個密碼註冊兩個帳號，去資料庫看兩筆的 `PasswordHash` 一樣嗎？為什麼？ |
| 5 / 3 | `AuthController.Login`、`Services/TokenService.cs` | 把拿到的 token 貼到 jwt.io 之類的解碼工具，看得到什麼？這代表 token 裡不能放什麼？ |
| 5 / 4 | `Program.cs` 的驗證設定、`UsersController.GetMe` | 把 token 最後一個字改掉再呼叫 `/users/me`，結果是什麼？為什麼伺服器知道被改過？ |
| 5 / 5 | `Login` 的三種失敗 | 三種失敗為什麼回一樣的訊息？ |
| 6 / 1–2 | `Models/User.cs` 的 `Roles`、`BooksController` 上的 `[Authorize(Roles = ...)]` | 沒帶 token、帶會員 token、帶館員 token 去新增書，各得到什麼狀態碼？401 和 403 差在哪？ |
| 6 / 3 | `UsersController.GetById` | 把那段檢查註解掉，會員能做到什麼不該做的事？ |
| 6 / 4 | `UsersController.GetAll`、`Deactivate` | 被停用的會員，手上還沒過期的 token 還能用嗎？試試看。這是問題嗎？ |
