# day2-class-and-list：類別與清單

## 怎麼執行

在 VS Code 左邊的檔案總管，對這個資料夾（`day2-class-and-list`）按右鍵，選「在整合式終端機中開啟」，輸入 `dotnet run`。
要停止程式，在終端機按 `Ctrl + C`。

想要一行一行看程式怎麼跑（除錯）的時候，在左邊的 Solution Explorer 對 `Week01.Day2.ClassAndList` 按右鍵，選 Debug 裡的 Start New Instance。

程式會在 http://localhost:5080 啟動。打開 `requests.http`，點每個請求上方的「Send Request」就能發送（需要安裝 REST Client 擴充套件）。

## 先讀、先猜、再動手

照順序做，每一題都先寫下你的猜測，再實際試。

1. 先猜：`GET /books` 會回傳幾筆資料？JSON 裡每一筆有哪些欄位？
2. 在清單裡加第 6 本書，重新執行確認它出現了。
3. 把某一本書的 `Price = 580` 改成 `Price = "很貴"` 會怎樣？為什麼？
4. 在 `Book.cs` 加一個 `Author`（作者）屬性，並幫每本書填上作者。
5. 停止程式再重新執行，你剛才在程式碼裡加的書還在嗎？如果是程式執行中才加進去的資料呢？（第 5 天會遇到）

全部做完、而且能用自己的話解釋每一行在做什麼之後，再去做今天的需求單。
