namespace LibraryApi.Exceptions;

// 自訂例外：用例外的「型別」表達發生了哪一種問題。
// Service 只管丟出來，不用知道 HTTP 狀態碼是什麼；轉成狀態碼是 Middleware 的事。

// 找不到資料 → 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

// 請求的內容不合格 → 400
public class InvalidRequestException : Exception
{
    public InvalidRequestException(string message) : base(message)
    {
    }
}

// 請求本身沒有錯，但是違反商業規則（館藏不足、狀態不允許）→ 409
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
