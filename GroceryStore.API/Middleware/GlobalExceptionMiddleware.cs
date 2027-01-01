using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using GroceryStore.Core.Common;
using GroceryStore.Core.Exceptions;

namespace GroceryStore.API.Middleware;

public sealed partial class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    ILocalizationService localization)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;

        ApplyRequestCulture(context);

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);

            var (statusCode, messageKey) = MapException(ex);
            var message = ResolveLocalizedMessage(messageKey);

            var response = ApiResponse<object>.Fail(
                messageKey: messageKey,
                message: message);

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsJsonAsync(response);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }

    private string ResolveLocalizedMessage(string messageKey)
    {
        var localized = localization.GetMessage(messageKey);

        // إذا رجّع القاموس نفس المفتاح يعني المفتاح غير معرّف في ملف اللغة
        if (string.IsNullOrWhiteSpace(localized) ||
            string.Equals(localized, messageKey, StringComparison.Ordinal))
        {
            return localization.GetMessage("common.unexpected_error");
        }

        return localized;
    }

    private static void ApplyRequestCulture(HttpContext context)
    {
        var headerLang = context.Request.Headers["x-lang"].FirstOrDefault()
                         ?? context.Request.Headers.AcceptLanguage.FirstOrDefault()?.Split(',').FirstOrDefault();

        if (string.IsNullOrWhiteSpace(headerLang)) return;

        var cultureName = headerLang.StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? "ar-JO" : "en-US";
        var culture = new CultureInfo(cultureName);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    private static (HttpStatusCode Status, string Key) MapException(Exception ex)
    {
        var oracleCode = FindOracleErrorCode(ex);
        if (oracleCode is not null)
        {
            return (HttpStatusCode.BadRequest, $"errors.{oracleCode}");
        }

        return ex switch
        {
            AccountInactiveException => (HttpStatusCode.Forbidden, "auth.account_inactive"),
            InvalidCredentialsException => (HttpStatusCode.Unauthorized, "auth.invalid_credentials"),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "common.unauthorized"),
            KeyNotFoundException => (HttpStatusCode.NotFound, "common.not_found"),
            ArgumentException => (HttpStatusCode.BadRequest, "common.validation_failed"),
            _ => (HttpStatusCode.InternalServerError, "common.unexpected_error")
        };
    }

    private static string? FindOracleErrorCode(Exception ex)
    {
        Exception? current = ex;
        while (current is not null)
        {
            var match = OracleErrorCodeRegex().Match(current.Message);
            if (match.Success)
            {
                return match.Groups["code"].Value;
            }
            current = current.InnerException;
        }
        return null;
    }

    [GeneratedRegex(@"\b(?<code>ERR_[A-Z0-9_]+)\b")]
    private static partial Regex OracleErrorCodeRegex();
}