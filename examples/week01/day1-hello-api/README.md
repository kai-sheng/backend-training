# day1-hello-api：第一個 API

## 怎麼執行

在 VS Code 左邊的檔案總管，對這個資料夾（`day1-hello-api`）按右鍵，選「在整合式終端機中開啟」，輸入 `dotnet run`。
要停止程式，在終端機按 `Ctrl + C`。

想要一行一行看程式怎麼跑（除錯）的時候，在左邊的 Solution Explorer 對 `Week01.Day1.HelloApi` 按右鍵，選 Debug 裡的 Start New Instance。

程式會在 http://localhost:5080 啟動。打開 `requests.http`，點每個請求上方的「Send Request」就能發送（需要安裝 REST Client 擴充套件）。

## 先讀、先猜、再動手

照順序做，每一題都先寫下你的猜測，再實際試。

1. 還沒執行之前先猜：用瀏覽器打開 http://localhost:5080/books 會看到什麼？
2. 把 `price` 的值改成 600，重新執行，結果哪裡變了？
3. 把 `"/books"` 改成 `"/library"`，原本的網址還打得開嗎？為什麼？
4. 把 `string title` 那一行的雙引號拿掉會怎樣？讀讀看錯誤訊息在說什麼。

全部做完、而且能用自己的話解釋每一行在做什麼之後，再去做今天的需求單。
