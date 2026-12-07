namespace LibraryApi.Dtos;

public static class BookValidator
{
    public static List<string> Validate(BookRequest request)
    {
        List<string> errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            errors.Add("書名必填");
        }
        else if (request.Title.Trim().Length > 100)
        {
            errors.Add("書名不可超過 100 個字");
        }

        if (request.Price <= 0)
        {
            errors.Add("價格必須大於 0");
        }

        if (request.Copies < 0)
        {
            errors.Add("館藏數量不可為負數");
        }

        return errors;
    }
}
