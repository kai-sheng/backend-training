# 第 11 週範例：Docker、docker compose、CI

程式跟第 9–10 週一樣，多了把它包成容器和自動化檢查需要的檔案。

| 檔案 | 用途 |
| --- | --- |
| `Dockerfile` | 怎麼把 API 做成一個映像檔 |
| `.dockerignore` | 做映像檔時不要複製進去的東西 |
| `docker-compose.yml` | 一個指令同時啟動 API 和資料庫 |
| `ci-example.yml` | GitHub Actions 的設定範例。要放到 repo 的 `.github/workflows/` 才會生效 |

`Program.cs` 有兩處不同：

- 啟動時會自動套用 migration，資料庫還沒準備好就等一下再試。
- 快取從記憶體換成 Redis（`Controllers/GenresController.cs`）。`docker-compose.yml` 多了一個 `redis` 服務。

## 執行

1. 在 `LibraryApi` 資料夾產生 migration（映像檔裡需要它）：

   ```
   dotnet ef migrations add InitialCreate
   ```

2. 如果你平常用的 `sqlserver` 容器正在執行，先停掉它，因為兩邊都要用 1433：

   ```
   docker stop sqlserver
   ```

3. 回到這個資料夾（有 `docker-compose.yml` 的那一層）：

   ```
   docker compose up --build
   ```

   M 系列晶片的 Mac 一樣需要 Docker Desktop 開啟 Rosetta。

4. 打開 http://localhost:8080/books 。這一次你的電腦上沒有執行 `dotnet run`，API 是在容器裡跑的。

5. 結束時按 `Ctrl + C`，然後：

   ```
   docker compose down
   ```

   加上 `-v` 會連資料一起刪掉。

## 每天看哪裡

| 天 | 看哪些檔案 | 先猜、再試 |
| --- | --- | --- |
| 1 | `Dockerfile` | 為什麼分成兩段（`sdk` 和 `aspnet`）？只用一段可以嗎？差在哪？ |
| 2 | `docker-compose.yml` | 連線字串裡的主機名稱為什麼是 `db` 不是 `localhost`？密碼是從哪裡來的？ |
| 2 | `Program.cs` 的重試迴圈 | 把重試拿掉，`docker compose up` 會發生什麼事？ |
| 2 | `Controllers/GenresController.cs`、`Program.cs` 的快取設定、compose 裡的 `redis` | 呼叫 `GET /genres` 之後執行 `docker compose exec redis redis-cli KEYS "*"`，看到什麼？用 `GET` 把內容印出來。把 `api` 重啟（`docker compose restart api`），快取還在嗎？第 9 週的記憶體快取重啟後還在嗎？ |
| 4 | `ci-example.yml` | 每一個步驟在做什麼？如果有一個測試失敗，PR 上會看到什麼？ |
