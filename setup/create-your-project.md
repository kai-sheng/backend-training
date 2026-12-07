# 建立你自己的專案（作品集）

教材 repo（`backend-training`）只用來讀。你自己寫的程式放在另一個資料夾，之後會變成 GitHub 上的 `ecommerce-order-api`，也就是你的作品。

## 1. 建立資料夾和專案

打開「終端機」（Terminal），一行一行輸入：

```
mkdir -p ~/Projects/ecommerce-order-api
cd ~/Projects/ecommerce-order-api
dotnet new web -n EcommerceApi -o src/EcommerceApi
dotnet new gitignore
```

每一行在做什麼：

| 指令 | 意思 |
| --- | --- |
| `mkdir -p ~/Projects/ecommerce-order-api` | 在你的家目錄底下建立 `Projects/ecommerce-order-api` 資料夾 |
| `cd ...` | 進到那個資料夾 |
| `dotnet new web -n EcommerceApi -o src/EcommerceApi` | 建立一個空的 Web API 專案，名稱是 `EcommerceApi`，放在 `src/EcommerceApi` |
| `dotnet new gitignore` | 產生 `.gitignore`，告訴 git 哪些檔案不用記錄（例如編譯產生的 `bin`、`obj`） |

做完之後資料夾長這樣：

```
ecommerce-order-api/
├── .gitignore
└── src/
    └── EcommerceApi/
        ├── EcommerceApi.csproj      專案的設定檔
        ├── Program.cs               你的程式從這裡開始
        ├── appsettings.json         設定值
        └── Properties/
            └── launchSettings.json  啟動時用哪個網址
```

專案放在 `src` 底下，是因為之後這個 repo 還會有別的東西：第 2 週的 `database/`、文件的 `docs/`、第 10 週的測試專案。一開始就留好位置，之後不用搬家。

## 2. 用 VS Code 開啟

在同一個終端機輸入：

```
code .
```

那個點代表「目前這個資料夾」。

如果出現 `command not found: code`：打開 VS Code，按 `Cmd + Shift + P`，輸入 `shell command`，選「Shell Command: Install 'code' command in PATH」，再回終端機重試。或是直接在 VS Code 用「檔案 → 開啟資料夾」選 `ecommerce-order-api`。

第一次開啟時 VS Code 會問你是否信任這個資料夾，選「是」。右下角會顯示 C# Dev Kit 正在載入專案，等它跑完。

**要開的是 `ecommerce-order-api` 這一層**，不是裡面的 `src` 或 `EcommerceApi`。

## 3. 執行

在 VS Code 按 `` Ctrl + ` ``（數字 1 左邊那個鍵）打開內建的終端機，輸入：

```
dotnet run --project src/EcommerceApi
```

看到類似這一行就代表成功了：

```
Now listening on: http://localhost:5123
```

數字每個人不一樣。用瀏覽器打開那個網址，會看到 `Hello World!`。

要停止程式，在終端機按 `Ctrl + C`。**每次改了程式都要停止再重新執行**，改動才會生效。

## 4. 把網址固定下來

打開 `src/EcommerceApi/Properties/launchSettings.json`，找到 `"http"` 那一段的 `applicationUrl`，改成：

```
"applicationUrl": "http://localhost:5080"
```

之後你的 API 就固定在 http://localhost:5080 ，`.http` 檔裡的網址不用一直改。

注意：教材的範例也用 5080。同一時間只能有一個程式用這個網址，要跑自己的專案之前，先把範例停掉。

## 5. 建立放請求的檔案

在 `src/EcommerceApi` 底下新增一個檔案 `requests.http`，內容：

```
@host = http://localhost:5080

### 首頁
GET {{host}}/
```

程式執行中的時候，點 `GET` 上方的「Send Request」，右邊會出現回應。之後每一張作業的驗收請求都加在這個檔案裡。

## 6. 開始寫

打開 `src/EcommerceApi/Program.cs`，回到第 1 週第 1 天的作業。

## 之後才需要做的事

| 什麼時候 | 做什麼 |
| --- | --- |
| 第 1 週第 6 天 | 在 `ecommerce-order-api` 資料夾執行 `git init`，在 GitHub 建立同名的公開 repo，第一次 push |
| 第 2 週 | 在 `ecommerce-order-api` 底下建立 `database/` 資料夾放 SQL 腳本 |
| 第 10 週 | 建立方案檔和測試專案，放在 `tests/` |

## 另一種建立方式

VS Code 也可以不打指令建立專案：按 `Cmd + Shift + P`，輸入 `.NET: New Project`，選「ASP.NET Core Empty」，再依畫面輸入名稱和位置。結果是一樣的。建議第一次用上面的指令，因為這些指令之後每天都會用到。
