// src/Nucleus.Abstractions/ILocalizationService.cs
namespace Nucleus.Abstractions.Interfaces;

public interface ILocalizationService
{
    string GetString(string key);
    void SetLanguage(string cultureCode);
    IEnumerable<string> AvailableLanguages { get; }
}