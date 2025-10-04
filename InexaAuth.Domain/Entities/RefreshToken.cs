namespace InexaAuth.Domain.Entities;

// Refresh Token
public class RefreshToken
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string UserId { get; set; } = string.Empty;
	public string Token { get; set; } = string.Empty;
	public string JwtId { get; set; } = string.Empty;
	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	public DateTimeOffset ExpiresAt { get; set; }
	public bool Used { get; set; }
	public bool Invalidated { get; set; }
	public string? UpdatedByEmail { get; set; }
}
