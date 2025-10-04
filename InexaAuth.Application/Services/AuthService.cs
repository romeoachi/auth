using InexaAuth.Application.DTOs;
using InexaAuth.Domain.Entities;
using InexaAuth.Domain.Providers;
using InexaAuth.Shareds.Exceptions;
using InexaAuth.Shareds.Mails;
using InexaAuth.Shareds.Services.Mailings.Senders;
using Microsoft.AspNetCore.Identity;

namespace InexaAuth.Application.Services;
public class AuthService(UserManager<ApplicationUser> userManager, IEmailSender emailService) : IAuthService
{
	public async Task<UserReadDto> CreateUserAsync(UserCreateDto dto)
	{
		var user = new ApplicationUser
		{
			Email = dto.Email,
			UserName = dto.UserName,
			FullName = dto.FullName
		};

		var result = await userManager.CreateAsync(user, dto.Password);
		if (!result.Succeeded)
			throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

		if (!string.IsNullOrEmpty(dto.RoleId))
			await userManager.AddToRoleAsync(user, dto.RoleId);

		return new UserReadDto
		{
			Id = user.Id,
			Email = user.Email,
			UserName = user.UserName,
			FullName = user.FullName,
			TwoFactorEnabled = user.TwoFactorEnabled
		};
	}

	public async Task<string> GenerateTwoFactorTokenAsync(string userId)
	{
		var user = await userManager.FindByIdAsync(userId)
			?? throw NotFoundUserException.Fail("Impossible de poursuivre l'authentification à double facteur", $"Utilisateur introuvable : {userId}");
		var token = await userManager.GenerateTwoFactorTokenAsync(user, IdentityCustomProvider.Authenticator2FA);
		await emailService.SendAsync(MailFormat.TEXT, $"to={user.Email}", $"body={token}");

		return token; // utile pour tests
	}

	// TODO : Ajouter CRUD complet + filtres Dapper + pagination
}