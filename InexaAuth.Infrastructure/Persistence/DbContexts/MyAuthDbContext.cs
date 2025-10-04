using InexaAuth.Domain.Entities;
using InexaAuth.Shareds.CurrentUsers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace InexaAuth.Infrastructure.Persistence.DbContexts;
public class AuthDbContext(DbContextOptions<AuthDbContext> options, ICurrentUserService currentUser)
	: IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{
	private readonly ICurrentUserService _currentUser = currentUser;
	public DbSet<AppSetting> AppSettings { get; set; }
	public DbSet<RefreshToken> RefreshTokens { get; set; }

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		// Map Identity tables to exact names
		builder.Entity<ApplicationUser>(b => b.ToTable("AspNetUsers"));
		builder.Entity<ApplicationRole>(b => b.ToTable("AspNetRoles"));
		builder.Entity<IdentityUserRole<string>>(b => b.ToTable("AspNetUserRoles"));
		builder.Entity<IdentityUserClaim<string>>(b => b.ToTable("AspNetUserClaims"));
		builder.Entity<IdentityRoleClaim<string>>(b => b.ToTable("AspNetRoleClaims"));
		builder.Entity<IdentityUserLogin<string>>(b => b.ToTable("AspNetUserLogins"));
		builder.Entity<IdentityUserToken<string>>(b => b.ToTable("AspNetUserTokens"));

		builder.Entity<AppSetting>(e =>
		{
			e.ToTable("AppSettings");
			e.HasIndex(a => new { a.Category, a.Key }).IsUnique();
			e.Property(a => a.Key).IsRequired().HasMaxLength(100);
			e.Property(a => a.Category).IsRequired().HasMaxLength(100);
		});

		builder.Entity<RefreshToken>(e =>
		{
			e.ToTable("AspNetUserRefreshTokens");
			e.HasKey(r => r.Id);
			e.Property(r => r.Token).IsRequired();
			e.Property(r => r.ExpiresAt).IsRequired();
			e.HasOne<ApplicationUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
		});
	}

	public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		foreach (var entry in ChangeTracker.Entries()
					 .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified))
		{
			if (_currentUser.IsAuthenticated)
			{
				if (entry.State == EntityState.Added)
				{
					entry.Property("CreatedByEmail").CurrentValue = _currentUser.Email;
					entry.Property("CreatedAt").CurrentValue = DateTimeOffset.UtcNow;
				}
				else if (entry.State == EntityState.Modified)
				{
					entry.Property("UpdatedByEmail").CurrentValue = _currentUser.Email;
					entry.Property("UpdatedAt").CurrentValue = DateTimeOffset.UtcNow;
				}
			}
		}
		return await base.SaveChangesAsync(cancellationToken);
	}
}

