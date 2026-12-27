using System.Net;
using System.Text.RegularExpressions;
using GroceryStore.Core.Common;

namespace GroceryStore.API.Middleware;

public sealed partial class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    ILocalizationService localization)
{
    public async Task InvokeAsync(HttpContext context)
    {
        ApplyRequestCulture(context);

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);

            var (statusCode, messageKey) = MapException(ex);
            var response = ApiResponse<object>.Fail(
                messageKey: messageKey,
                message: localization.GetMessage(messageKey));

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(response);
        }
    }

    private static void ApplyRequestCulture(HttpContext context)
    {
        var headerLang = context.Request.Headers["x-lang"].FirstOrDefault()
                         ?? context.Request.Headers.AcceptLanguage.FirstOrDefault()?.Split(',').FirstOrDefault();

        if (string.IsNullOrWhiteSpace(headerLang)) return;

        var cultureName = headerLang.StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? "ar-JO" : "en-US";
        var culture = new System.Globalization.CultureInfo(cultureName);
        System.Globalization.CultureInfo.CurrentCulture = culture;
        System.Globalization.CultureInfo.CurrentUICulture = culture;
    }

    private static (HttpStatusCode Status, string Key) MapException(Exception ex)
    {
        var match = OracleErrorCodeRegex().Match(ex.Message);
        if (match.Success)
        {
            var code = match.Groups["code"].Value;
            var mappedKey = $"errors.{code}";
            return (HttpStatusCode.BadRequest, mappedKey);
        }

        return ex switch
        {
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "common.unauthorized"),
            KeyNotFoundException => (HttpStatusCode.NotFound, "common.not_found"),
            ArgumentException => (HttpStatusCode.BadRequest, "common.validation_failed"),
            _ => (HttpStatusCode.InternalServerError, "common.unexpected_error")
        };
    }

    [GeneratedRegex(@"\b(?<code>ERR_[A-Z0-9_]+)\b")]
    private static partial Regex OracleErrorCodeRegex();
}