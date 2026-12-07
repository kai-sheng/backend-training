# 範例：呼叫第三方 API

我們的 API 去呼叫別人的 API。這裡用的是 Open Library（公開的書籍資料庫，不需要申請金鑰）：輸入 ISBN，回傳書名和頁數。

對應的作業在 [`tickets/integration`](../../tickets/integration/README.md)。作業用的是匯率和金流，範例用的是書籍資料。

## 執行

在這個資料夾的終端機輸入 `dotnet run`，然後用 `requests.http` 發請求。這個範例不需要資料庫，但是需要網路。

## 看哪裡

| 檔案 | 看什麼 |
| --- | --- |
| `requests.http` 上半部 | 寫程式之前，先直接打對方的 API，看清楚它回什麼 |
| `OpenLibrary/OpenLibraryDtos.cs` | 對方的形狀和我們自己的形狀分成兩個類別 |
| `OpenLibrary/OpenLibraryClient.cs` | 跟對方講話的程式集中在這裡，以及五種可能的結果各怎麼處理 |
| `Program.cs` | `AddHttpClient` 的註冊、網址和逾時從設定讀、外部服務失敗時回 502 |

## 先猜、再試

1. 直接打 `https://openlibrary.org/isbn/9780140328721.json`：回應裡有幾個欄位？我們的 `OpenLibraryBook` 只寫了三個，其他的去哪了？
2. 把 `appsettings.json` 的 `TimeoutSeconds` 改成 `0`（或很小的數字），會進到 `OpenLibraryClient` 的哪一個 `catch`？用戶端看到什麼？
3. 把 `BaseUrl` 改成一個不存在的網域，又會進到哪一個 `catch`？
4. 把 `[JsonPropertyName("number_of_pages")]` 拿掉，頁數還拿得到嗎？為什麼？
5. 把電腦的網路關掉再查一次。我們的 API 會整個當掉，還是好好地回一個錯誤？
6. `Program.cs` 的 `/lookup` 裡沒有出現 `OpenLibraryBook`，只有 `BookInfo`。這樣安排的好處是什麼？
