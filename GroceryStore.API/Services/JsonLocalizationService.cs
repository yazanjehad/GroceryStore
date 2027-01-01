using System.Globalization;
using System.Text.Json;
using GroceryStore.Core.Common;

namespace GroceryStore.API.Services;

public sealed class JsonLocalizationService : ILocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _catalogs;

    public JsonLocalizationService(IWebHostEnvironment env)
    {
        var basePath = Path.Combine(env.ContentRootPath, "Localization");
        _catalogs = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["en"] = LoadFlatten(Path.Combine(basePath, "en.json")),
            ["ar"] = LoadFlatten(Path.Combine(basePath, "ar.json"))
        };
    }

    public string GetMessage(string key, string? culture = null, params object[] args)
    {
        var lang = ResolveLang(culture);
        string? template = null;

        if (_catalogs.TryGetValue(lang, out var dict) && dict.TryGetValue(key, out var val))
        {
            template = val;
        }
        else if (_catalogs.TryGetValue("en", out var enDict) && enDict.TryGetValue(key, out var fallback))
        {
            template = fallback;
        }

        template ??= key;
        return args.Length > 0 ? string.Format(CultureInfo.InvariantCulture, template, args) : template;
    }

    private static string ResolveLang(string? culture)
    {
        var target = culture ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return target.StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
    }

    private static Dictionary<string, string> LoadFlatten(string filePath)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(filePath)) return result;

        using var doc = JsonDocument.Parse(File.ReadAllText(filePath));
        FlattenElement(doc.RootElement, prefix: null, result);
        return result;
    }

    private static void FlattenElement(JsonElement el, string? prefix, Dictionary<string, string> output)
    {
        if (el.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in el.EnumerateObject())
            {
                var key = string.IsNullOrEmpty(prefix) ? prop.Name : $"{prefix}.{prop.Name}";
                FlattenElement(prop.Value, key, output);
            }
        }
        else if (!string.IsNullOrEmpty(prefix))
        {
            output[prefix] = el.ToString();
        }
    }
}