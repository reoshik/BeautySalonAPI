using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonAPI;

public class ApiException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}

public class ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception error) when (!context.Response.HasStarted)
        {
            var (status, detail) = error switch
            {
                ApiException ex => (ex.Status, ex.Message),
                DbUpdateException { InnerException: SqliteException { SqliteErrorCode: 19 } }
                    => (409, "Нарушена связь данных. Проверьте связанные записи на приём."),
                _ => (500, "Внутренняя ошибка сервера.")
            };
            if (status == 500)
                logger.LogError(error, "Ошибка запроса {Path}", context.Request.Path);

            context.Response.Clear();
            await Results.Problem(statusCode: status, detail: detail,
                instance: context.Request.Path, extensions: new Dictionary<string, object?>
                {
                    ["traceId"] = context.TraceIdentifier
                }).ExecuteAsync(context);
        }
    }
}
