namespace InexaAuth.Shareds.Loggins.Context;
public static class RequestContext
{
	private static AsyncLocal<Dictionary<string, object?>> _data = new();

	private static Dictionary<string, object?> Data
	{
		get
		{
			if (_data.Value == null)
				_data.Value = [];
			return _data.Value;
		}
	}

	public static void Set(string key, object? value) => Data[key] = value;
	public static T? Get<T>(string key) => Data.TryGetValue(key, out var value) ? (T?)value : default;
	public static IEnumerable<KeyValuePair<string, object?>> GetAll() => Data;
	public static void Clear() => Data.Clear();
}
