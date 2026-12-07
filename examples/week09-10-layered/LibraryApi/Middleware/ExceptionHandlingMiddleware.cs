using LibraryApi.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Middleware;

// Middleware：每個請求進來和出去都會經過的關卡。
// 這一個負責接住後面任何地方丟出來的例外，轉成格式一致的錯誤回應。
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // 交給下一關（最後會到 Controller）。
            await _next(context);
        }
        catch (Exception ex)
        {
            int status = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                InvalidRequestException => StatusCodes.Status400BadRequest,
                BusinessRuleException => StatusCodes.Status409Conflict,
                // 樂觀鎖：存檔時發現資料已經被別人改過。
                DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError,
            };

            string title = ex switch
            {
                DbUpdateConcurrencyException => "資料剛剛被其他人更新，請重新操作",
                NotFoundException or InvalidRequestException or BusinessRuleException => ex.Message,
                // 沒預期到的錯誤：細節只寫進 log，不回給用戶端，避免洩漏內部資訊。
                _ => "伺服器發生錯誤",
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(ex, "未預期的錯誤：{Method} {Path}", context.Request.Method, context.Request.Path);
            }
            else
            {
                _logger.LogWarning("請求被拒絕（{Status}）：{Message}", status, ex.Message);
            }

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title });
        }
    }
}
