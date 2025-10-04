using InexaAuth.Shareds.AppSettings;

namespace InexaAuth.Shareds.Settings;
public interface ISecureAppSettingsService
{
	Task<string> GetValueAsync(string key);
	Task SeedDefaultsAsync();
	Task SetValueAsync(string key, string value, AppSettingCategory category = AppSettingCategory.Other);
}
