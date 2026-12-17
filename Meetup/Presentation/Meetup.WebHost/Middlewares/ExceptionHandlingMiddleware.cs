using System.Net;
using System.Text.Json;
using Meetup.Domain.Exceptions;


namespace Meetup.WebHost.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Ошибка при обработке запроса");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.BadRequest; // По умолчанию 400
        var result = exception.Message;

        // Тут мы перехватываем доменные исключения и отдаем их текст на фронт
        if (exception is InvalidOperationException or ArgumentException or EventFullException or AlreadyRegisteredException)
        {
            code = HttpStatusCode.BadRequest;
        }
        else if (exception is Exception)
        {
            code = HttpStatusCode.InternalServerError; // 500 (если что-то сломалось в коде)
            result = "Внутренняя ошибка сервера";
        }
        // В методе HandleExceptionAsync добавь проверку на DbUpdateException:
        if (exception is InvalidOperationException or ArgumentException or EventFullException or AlreadyRegisteredException)
        {
            code = HttpStatusCode.BadRequest;
        }
        // ДОБАВЛЯЕМ ЭТО:
        else if (exception is Microsoft.EntityFrameworkCore.DbUpdateException dbEx && dbEx.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23505")
        {
            code = HttpStatusCode.BadRequest;
            result = "Запись с такими уникальными данными уже существует в базе.";
        }
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        var json = JsonSerializer.Serialize(new { error = result });
        return context.Response.WriteAsync(json);
        
        
    }
}