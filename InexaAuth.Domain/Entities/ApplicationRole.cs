using Microsoft.AspNetCore.Identity;

namespace InexaAuth.Domain.Entities;

public class ApplicationRole : IdentityRole
{
	public string? Description { get; set; }
	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	public DateTimeOffset? ExpiresAt { get; set; }
	public string? UpdatedByEmail { get; set; }
}
