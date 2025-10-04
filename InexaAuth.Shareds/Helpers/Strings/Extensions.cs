namespace InexaAuth.Shareds.Helpers.Strings;

public static class Extensions
{
	public static List<string> GetListFrom(this string? content)
	{
		if (string.IsNullOrWhiteSpace(content))
			return [];
		char[] _separateur = [',', ';', ' ', '|'];
		return [.. content!.Split(_separateur, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
	}
}
