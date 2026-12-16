using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NorthwindProducts.Api.Exceptions;

namespace NorthwindProducts.Api.Infrastructure;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            BusinessRuleException => (StatusCodes.Status400BadRequest, "請求不符合商業規則"),
            _ => (StatusCodes.Status500InternalServerError, "系統發生錯誤，請稍後再試")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            // 完整的錯誤細節只記在 log，不回傳給前端
            _logger.LogError(exception, "未處理的例外");
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            // 商業規則的訊息可以給前端看；非預期錯誤不回傳任何內部資訊
            Detail = status == StatusCodes.Status400BadRequest ? exception.Message : null,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}