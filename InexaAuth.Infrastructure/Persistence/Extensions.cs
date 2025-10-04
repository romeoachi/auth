using InexaAuth.Domain.Entities;
using InexaAuth.Domain.Providers;
using InexaAuth.Infrastructure.Persistence.DbContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InexaAuth.Infrastructure.Persistence;
public static class Extensions
{
	public static IServiceCollection AddAuthDatabaseSettings(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<AuthDbContext>(options =>
			options.UseSqlServer(configuration.GetConnectionString("Identity")));

		services
			.AddIdentity<ApplicationUser, ApplicationRole>(options =>
			{
				options.Lockout.MaxFailedAccessAttempts = 5;
				options.Password.RequiredLength = 12;
				options.Password.RequireDigit = true;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireUppercase = true;
				options.Password.RequireLowercase = true;
				options.User.RequireUniqueEmail = true;
				options.SignIn.RequireConfirmedEmail = true;

				// 2FA via email
				//options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider; // Nom du provider
				//options.Tokens.ProviderMap.Add(TokenOptions.DefaultEmailProvider, new TokenProviderDescriptor(typeof(EmailTokenProvider<ApplicationUser>)));

				// Mapping des providers
				options.Tokens.EmailConfirmationTokenProvider = IdentityCustomProvider.EmailConfirmation;
				options.Tokens.PasswordResetTokenProvider = IdentityCustomProvider.PasswordReset;
				options.Tokens.AuthenticatorTokenProvider = IdentityCustomProvider.Authenticator2FA;
			})
			.AddRoles<ApplicationRole>()
		   .AddEntityFrameworkStores<AuthDbContext>()
		   .AddDefaultTokenProviders();
		//.AddTokenProvider<EmailTokenProvider<ApplicationUser>>(IdentityCustomProvider.EmailConfirmation)
		//.AddTokenProvider<EmailTokenProvider<ApplicationUser>>(IdentityCustomProvider.PasswordReset)
		//.AddTokenProvider<EmailTwoFactorTokenProvider<ApplicationUser>>(IdentityCustomProvider.Authenticator2FA);


		////Option authentication en 2FA de 1 à 3min options par défaut
		//services.Configure<IdentityOptions>(options =>
		//{
		//	options.Tokens.AuthenticatorTokenProvider = IdentityCustomProvider.Authenticator2FA; // Durée du token 2FA
		//});
		///
		/// ou
		///
		///
		/// Si vous utiliser une option personalisée du délais, dans ce cas implemeter avec le code suivant:
		/// _userManager.GenerateTwoFactorTokenAsync(user, "2FA");
		/// expl: "2FA" est une valeur arbitraire de IdentityCustomProvider.Authenticator2FA
		///
		services.Configure<DataProtectionTokenProviderOptions>(IdentityCustomProvider.Authenticator2FA, options =>
		{
			options.TokenLifespan = TimeSpan.FromMinutes(4); // Durée pour réinitialiser un mot de passe
		});

		services.Configure<DataProtectionTokenProviderOptions>(IdentityCustomProvider.PasswordReset, options =>
		{
			options.TokenLifespan = TimeSpan.FromMinutes(10); // Durée pour réinitialiser un mot de passe
		});

		services.Configure<DataProtectionTokenProviderOptions>(IdentityCustomProvider.EmailConfirmation, options =>
		{
			options.TokenLifespan = TimeSpan.FromHours(24); // Durée pour la confirmation du mail
		});

		return services;
	}
}
