namespace GroceryStore.Core.Common;

public interface ILocalizationService
{
    string GetMessage(string key, string? culture = null, params object[] args);
}