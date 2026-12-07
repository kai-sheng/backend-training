# day3-get-by-id：if / else 與 404

## 怎麼執行

在 VS Code 左邊的檔案總管，對這個資料夾（`day3-get-by-id`）按右鍵，選「在整合式終端機中開啟」，輸入 `dotnet run`。
要停止程式，在終端機按 `Ctrl + C`。

想要一行一行看程式怎麼跑（除錯）的時候，在左邊的 Solution Explorer 對 `Week01.Day3.GetById` 按右鍵，選 Debug 裡的 Start New Instance。

程式會在 http://localhost:5080 啟動。打開 `requests.http`，點每個請求上方的「Send Request」就能發送（需要安裝 REST Client 擴充套件）。

## 先讀、先猜、再動手

照順序做，每一題都先寫下你的猜測，再實際試。

1. 先猜：`GET /books/3` 回傳什麼？`GET /books/999` 呢？狀態碼各是多少？
2. 哪一行決定了要回 404？
3. 把 `book == null` 改成 `book != null`，兩個請求的結果會變成怎樣？先猜再試。
4. `GET /books/abc` 會發生什麼事？為什麼跟 999 的結果不一樣？
5. 把找不到時的訊息改成包含編號，例如「找不到編號 999 的書」。

全部做完、而且能用自己的話解釋每一行在做什麼之後，再去做今天的需求單。
