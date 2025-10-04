namespace InexaAuth.Domain.Entities;

// AppSettings
public class AppSetting
{
	public int Id { get; set; }
	public string Category { get; set; } = string.Empty;
	public string Key { get; set; } = string.Empty;
	public string Value { get; set; } = string.Empty;
	public bool Encrypted { get; set; } = false;
	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	public DateTimeOffset? UpdatedAt { get; set; }
}
