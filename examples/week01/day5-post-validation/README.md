# day5-post-validation：新增資料、驗證、方法

## 怎麼執行

在 VS Code 左邊的檔案總管，對這個資料夾（`day5-post-validation`）按右鍵，選「在整合式終端機中開啟」，輸入 `dotnet run`。
要停止程式，在終端機按 `Ctrl + C`。

想要一行一行看程式怎麼跑（除錯）的時候，在左邊的 Solution Explorer 對 `Week01.Day5.PostValidation` 按右鍵，選 Debug 裡的 Start New Instance。

程式會在 http://localhost:5080 啟動。打開 `requests.http`，點每個請求上方的「Send Request」就能發送（需要安裝 REST Client 擴充套件）。

## 先讀、先猜、再動手

照順序做，每一題都先寫下你的猜測，再實際試。

1. 先猜：新增成功後，新書的 Id 會是多少？連續新增兩次呢？
2. 新增一本書之後呼叫 `GET /books`，它在裡面嗎？停止程式再啟動，它還在嗎？為什麼？
3. 三個驗證的 if 順序對調，結果會不一樣嗎？如果書名空白而且價格是 0，會看到哪一個錯誤訊息？
4. `GetNextId` 如果清單是空的，會回傳多少？
5. 加一條驗證：類別（genre）必填。
6. GET 和 POST 打的是同一個網址 `/books`，伺服器怎麼知道要執行哪一段？

全部做完、而且能用自己的話解釋每一行在做什麼之後，再去做今天的需求單。
