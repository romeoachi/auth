using Microsoft.AspNetCore.Identity;

namespace InexaAuth.Domain.Entities;

public class ApplicationUser : IdentityUser
{
	public string FullName { get; set; } = string.Empty;
	public bool IsRoot { get; set; }
	public bool TwoFactorEnabledByEmail { get; set; } = true;
	public bool IsSuspended { get; set; }
	public bool IsDeactivated { get; set; }
	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
	public DateTimeOffset? UpdatedAt { get; set; }
	public string? UpdatedByEmail { get; set; }
}