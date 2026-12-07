# 主題對照表

常見的面試主題，各在課程的哪裡學到。括號裡是作業的難度；沒有標示的代表那一天整天都在處理這個主題。

標示為普通或簡單的是必做。標示為困難或挑戰的，如果這個主題對你的求職很重要，請不要跳過。

| 分類 | 主題 | 在哪裡 |
| --- | --- | --- |
| C# 基礎 | 實值型別與參考型別 | 第 1 週第 5 天（普通） |
| C# 基礎 | 類別、物件、集合 | 第 1 週第 2 天 |
| C# 基礎 | 介面與抽象類別 | 第 9 週第 1 天（介面）、第 9 週第 2 天（普通：比較；困難：兩種版本實作） |
| C# 基礎 | async / await | 第 3 週第 3 天；bug 單 week03/bug2 |
| C# 基礎 | `IEnumerable<T>` 與 `IQueryable<T>`、延遲執行 | 第 3 週第 3 天（普通：實驗；困難：延遲執行） |
| C# 基礎 | LINQ | 第 1 週第 4 天起，第 3–4 週大量使用 |
| ASP.NET Core | 依賴注入與三種生命週期 | 第 9 週第 1 天（普通：三種生命週期實驗；困難：captive dependency） |
| ASP.NET Core | Middleware 管線 | 第 9 週第 3 天（例外處理）、第 9 週第 5 天（普通：自己寫 middleware、順序實驗）、第 5 週第 4 天（驗證與授權的順序） |
| ASP.NET Core | 參數綁定（Model Binding） | 第 1 週第 3–5 天（路徑、查詢字串、body）、第 4 週第 4 天（普通：四種來源對照與失敗實驗） |
| ASP.NET Core | DTO | 第 4 週第 3 天 |
| ASP.NET Core | 全域例外處理 | 第 9 週第 3 天 |
| ASP.NET Core | Controller 與 Minimal API | 第 1–3 週（Minimal API）、第 4 週第 4–5 天（改寫成 Controller） |
| ASP.NET Core | 驗證與授權、JWT | 第 5–6 週 |
| ASP.NET Core | Logging | 第 9 週第 5 天 |
| 資料庫 | SQL、JOIN、GROUP BY、索引 | 第 2 週 |
| 資料庫 | 交易（Transaction） | 第 2 週第 6 天、第 7 週第 4 天（下單）、第 8 週第 3 天（取消） |
| 資料庫 | 鎖：共用鎖、排他鎖、更新鎖、死結 | 第 10 週第 4 天；範例 `locks-demo.sql` |
| 資料庫 | 隔離等級 | 第 10 週第 4 天（普通：髒讀；困難：四種等級逐一驗證） |
| 資料庫 | 樂觀鎖、悲觀鎖、條件式更新 | 第 10 週第 5 天（簡單：樂觀鎖；普通：另外兩種加比較表） |
| EF Core | DbContext、實體、migration | 第 3 週第 1–2 天 |
| EF Core | 追蹤（Tracking 與 NoTracking） | 第 3 週第 4 天（普通：實驗並套用到唯讀查詢） |
| EF Core | 關聯、Include、投影 | 第 3 週第 5 天 |
| EF Core | N+1 查詢 | bug 單 week03/bug1；第 7 週第 5 天 |
| 快取 | MemoryCache | 第 9 週第 4 天 |
| 快取 | Redis（分散式快取） | 第 11 週第 2 天（普通） |
| 快取 | 快取失效、穿透、擊穿 | 第 9 週第 4 天（普通：失效；挑戰：穿透與擊穿） |
| 快取 | 分散式鎖 | 第 10 週第 5 天（挑戰：分析）、第 11 週第 2 天（挑戰：實作） |
| 可靠性 | 冪等 | 第 10 週第 6 天 |
| 可靠性 | 超賣與併發測試 | 第 7 週第 4 天（挑戰：觀察）、第 10 週第 4–5 天 |
| 測試 | 單元測試、Theory、Service 測試 | 第 10 週第 1–3 天 |
| 測試 | 整合測試 | 第 10 週第 3 天（挑戰） |
| 維運 | Docker、docker compose | 第 11 週第 1–2 天 |
| 維運 | 部署、CI | 第 11 週第 3–4 天 |
| 安全 | 密碼雜湊、機密管理 | 第 5 週第 2、6 天 |
| 安全 | 越權存取（IDOR） | 第 6 週第 3 天 |
| C# 語言專題 | 一般方法與靜態方法 | 第 1 週第 6 天；`tickets/csharp/01.md` |
| C# 語言專題 | 修飾詞與封裝 | 第 3 週第 1 天；`tickets/csharp/02.md` |
| C# 語言專題 | 參數傳遞：ref、out、params | 第 1 週第 5 天；`tickets/csharp/03.md` |
| C# 語言專題 | 擴充方法 | 第 4 週第 2 天；`tickets/csharp/04.md` |
| C# 語言專題 | 把方法當參數：委派、Func、Action、lambda | 第 4 週第 1 天；`tickets/csharp/05.md` |
| C# 語言專題 | 事件 | 第 8 週第 2 天；`tickets/csharp/06.md` |
| C# 語言專題 | 繼承、virtual、override、abstract、sealed | 第 9 週第 2 天；`tickets/csharp/07.md` |
| C# 語言專題 | 泛型 | 第 6 週第 4 天；`tickets/csharp/08.md` |
| C# 語言專題 | 例外處理與 using | 第 9 週第 3 天；`tickets/csharp/09.md` |
| C# 語言專題 | null、class、record、struct | 第 4 週第 3 天；`tickets/csharp/10.md` |
| C# 語言專題 | 集合 | 第 3 週第 5 天；`tickets/csharp/11.md` |
| C# 語言專題 | async / await 深入 | 第 3 週第 6 天；`tickets/csharp/12.md` |
| 串接第三方 | 讀懂 API 文件、驗證方式、頻率限制 | 第 4 週第 5 天；`tickets/integration/01.md` |
| 串接第三方 | HttpClient、IHttpClientFactory、逾時、降級、重試 | 第 9 週第 6 天；`tickets/integration/02.md` |
| 串接第三方 | Webhook、簽章驗證、重複通知、金流測試環境、對帳 | 第 11 週第 4 天；`tickets/integration/03.md` |
