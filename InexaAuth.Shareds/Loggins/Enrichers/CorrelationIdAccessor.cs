namespace InexaAuth.Shareds.Loggins.Enrichers;

public static class CorrelationIdAccessor
{
	private static AsyncLocal<string?> current = new();
	public static string Current
	{
		get => current.Value ?? "N/A";
		set => current.Value = value;
	}
}