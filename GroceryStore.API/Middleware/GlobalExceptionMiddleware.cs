using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using FluentValidation;
using GroceryStore.Core.Common;
using GroceryStore.Core.Exceptions;

namespace GroceryStore.API.Middleware;

public sealed partial class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    ILocalizationService localization)
{
    private static readonly string[] DomainMessagePrefixes =
    [
        "roles.",
        "categories.",
        "units.",
        "orders.",
        "products.",
        "inventory.",
        "validation."
    ];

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

            if (context.Response.HasStarted)
            {
                logger.LogWarning("Response has already started; skipping error payload write.");
                throw;
            }

            var (statusCode, messageKey) = MapException(ex);
            var (resolvedKey, message) = ResolveLocalization(messageKey);

            var response = ApiResponse<object>.Fail(
                messageKey: resolvedKey,
                message: message);

            context.Response.Clear();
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

    private (string Key, string Message) ResolveLocalization(string messageKey)
    {
        var localized = localization.GetMessage(messageKey);

        if (string.IsNullOrWhiteSpace(localized) ||
            string.Equals(localized, messageKey, StringComparison.Ordinal))
        {
            const string fallbackKey = "common.unexpected_error";
            var fallbackMessage = localization.GetMessage(fallbackKey);
            return (fallbackKey, string.IsNullOrWhiteSpace(fallbackMessage) ? fallbackKey : fallbackMessage);
        }

        return (messageKey, localized);
    }

    private static void ApplyRequestCulture(HttpContext context)
    {
        var headerLang = context.Request.Headers["x-lang"].FirstOrDefault()
                         ?? context.Request.Headers.AcceptLanguage.FirstOrDefault()?.Split(',').FirstOrDefault();

        if (string.IsNullOrWhiteSpace(headerLang)) return;

        var normalized = headerLang.Trim().Split(';').FirstOrDefault() ?? string.Empty;
        var cultureName = normalized.StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? "ar-JO" : "en-US";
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

        if (ex is InvalidOperationException invalidOp &&
            TryMatchDomainKey(invalidOp.Message, out var invalidOpKey))
        {
            return (HttpStatusCode.BadRequest, invalidOpKey);
        }

        if (ex is ArgumentOutOfRangeException argRange &&
            TryMatchDomainKey(argRange.Message, out var argRangeKey))
        {
            return (HttpStatusCode.BadRequest, argRangeKey);
        }

        return ex switch
        {
            AccountInactiveException => (HttpStatusCode.Forbidden, "auth.account_inactive"),
            InvalidCredentialsException => (HttpStatusCode.Unauthorized, "auth.invalid_credentials"),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "common.unauthorized"),
            KeyNotFoundException => (HttpStatusCode.NotFound, "common.not_found"),
            ValidationException => (HttpStatusCode.BadRequest, "common.validation_failed"),
            ArgumentException => (HttpStatusCode.BadRequest, "common.validation_failed"),
            _ => (HttpStatusCode.InternalServerError, "common.unexpected_error")
        };
    }

    private static bool TryMatchDomainKey(string? message, out string matchedKey)
    {
        matchedKey = string.Empty;
        if (string.IsNullOrWhiteSpace(message))
            return false;

        var candidate = message.Split('\n').First().Split(':').Last().Trim();
        foreach (var prefix in DomainMessagePrefixes)
        {
            if (candidate.StartsWith(prefix, StringComparison.Ordinal))
            {
                matchedKey = candidate;
                return true;
            }
        }

        return false;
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