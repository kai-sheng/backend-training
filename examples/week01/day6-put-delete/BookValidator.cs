// 驗證規則集中放在這裡。新增和修改都呼叫同一個方法，
// 規則要改的時候只需要改這一個地方。
public static class BookValidator
{
    // 回傳錯誤訊息；如果資料沒問題就回傳 null。
    public static string? Validate(BookRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return "書名必填";
        }

        if (request.Price <= 0)
        {
            return "價格必須大於 0";
        }

        if (request.Copies < 0)
        {
            return "館藏數量不可為負";
        }

        return null;
    }
}
