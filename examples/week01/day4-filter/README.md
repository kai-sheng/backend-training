# day4-filter：迴圈與篩選

## 怎麼執行

用 Visual Studio 開啟 repo 根目錄的 `BackendTraining.slnx`，在方案總管對 `Week01.Day4.Filter` 按右鍵，選「設定為啟始專案」，再按 F5。
或是在這個資料夾開終端機，輸入 `dotnet run`。

程式會在 http://localhost:5080 啟動。打開 `requests.http`，點每個請求上方的「Send Request」就能發送。

## 先讀、先猜、再動手

照順序做，每一題都先寫下你的猜測，再實際試。

1. 先猜：`GET /books?genre=小說&maxPrice=300` 會回傳哪幾本？
2. 迴圈總共跑了幾次？跟符合條件的書有幾本有關係嗎？
3. 把 `&&` 改成 `||`，同一個請求的結果會變成什麼？為什麼？
4. 加一個新條件 `inStock`：帶 `inStock=true` 時只回傳館藏數量大於 0 的書。
5. 把 foreach 那段註解掉，改用下面註解裡的 LINQ 版本，確認結果一樣。

全部做完、而且能用自己的話解釋每一行在做什麼之後，再去做今天的需求單。
