namespace InexaAuth.Shareds.Services.Redis;

public interface IRedisService
{
	Task<T?> GetAsync<T>(string key);
	Task RemoveAsync(string key);
	Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
}
