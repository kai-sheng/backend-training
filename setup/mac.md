# Mac 環境安裝

## 第 1 週之前

### 1. Visual Studio Code

到 VS Code 官方網站下載 Mac 版，安裝後開啟。

### 2. .NET SDK

到 .NET 官方網站下載 .NET 10 SDK 的 macOS 安裝檔。M 系列晶片選 Arm64，Intel 晶片選 x64。
不確定是哪一種的話，點左上角的蘋果圖示，選「關於這台 Mac」，看「晶片」或「處理器」那一行。

裝完後打開「終端機」，輸入下面這行，有顯示版本號碼就是成功：

```
dotnet --version
```

### 3. VS Code 擴充套件

在 VS Code 左邊點擴充套件的圖示（四個方塊），搜尋並安裝：

| 擴充套件 | 用途 |
| --- | --- |
| C# Dev Kit | 寫 C#、執行和除錯 |
| REST Client | 在 `.http` 檔裡發送請求 |

### 4. 確認

用 VS Code 開啟 `backend-training` 資料夾，照 `examples/week01/day1-hello-api/README.md` 的說明把第一個範例跑起來。
用瀏覽器打開 http://localhost:5080/books 看得到資料，就代表環境沒問題。

## 第 2 週之前

SQL Server 沒有 Mac 版，所以用 Docker 在一個「容器」裡執行它。容器可以先想成一台裝在你電腦裡的小電腦，第 11 週會正式學。

### 1. Docker Desktop

到 Docker 官方網站下載 Docker Desktop 的 Mac 版（一樣要選對晶片），安裝後開啟，等它顯示正在執行。

**M 系列晶片要多做一步**：到 Docker Desktop 的 Settings，找到「Use Rosetta for x86_64/amd64 emulation on Apple Silicon」，確認是開啟的。

### 2. 啟動 SQL Server

在終端機執行下面的指令。把 `<你的密碼>` 換成你自己的密碼：至少 8 個字，要有大寫字母、小寫字母和數字。把密碼記下來。

M 系列晶片：

```
docker run --platform linux/amd64 -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<你的密碼>" -p 1433:1433 --name sqlserver -v sqlserver-data:/var/opt/mssql -d mcr.microsoft.com/mssql/server:2022-latest
```

Intel 晶片：

```
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<你的密碼>" -p 1433:1433 --name sqlserver -v sqlserver-data:/var/opt/mssql -d mcr.microsoft.com/mssql/server:2022-latest
```

這行指令的意思：

| 部分 | 意思 |
| --- | --- |
| `--name sqlserver` | 幫這個容器取名叫 sqlserver |
| `-p 1433:1433` | 讓你的 Mac 可以透過 1433 這個連接埠連到它 |
| `-v sqlserver-data:/var/opt/mssql` | 把資料存在容器外面。這樣就算容器被刪掉，資料還在 |
| `-d` | 在背景執行 |

確認它有在執行：

```
docker ps
```

看得到名稱是 `sqlserver` 的那一列就是成功。如果沒有，執行 `docker logs sqlserver` 看錯誤訊息。

### 3. 之後每次要用的時候

電腦重開機之後，容器不會自己啟動。先開啟 Docker Desktop，再執行：

```
docker start sqlserver
```

### 4. 從 VS Code 連線

1. 安裝擴充套件 **SQL Server (mssql)**。
2. 左邊會多一個 SQL Server 的圖示，點進去，新增連線：

   | 欄位 | 填什麼 |
   | --- | --- |
   | Server name | `localhost,1433` |
   | Authentication type | SQL Login |
   | User name | `sa` |
   | Password | 你剛才設定的密碼 |
   | Trust server certificate | 勾選 |

3. 連線成功後，開啟 `examples/week02/day1-create-tables.sql`，選取前面幾行，按 `Cmd + Shift + E` 執行。

### 遇到問題

- 容器啟動後馬上就停了：多半是密碼不符合規則，或是 M 系列晶片沒有開 Rosetta。用 `docker logs sqlserver` 看原因。修正後先執行 `docker rm sqlserver` 再重新執行 `docker run`。
- 連不上：確認 `docker ps` 看得到 sqlserver，而且 Server name 用的是逗號（`localhost,1433`），不是冒號。
