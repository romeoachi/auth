using InexaAuth.Application.DTOs;

namespace InexaAuth.Application.Services;
public interface IAuthService
{
	Task<UserReadDto> CreateUserAsync(UserCreateDto dto);
	Task<string> GenerateTwoFactorTokenAsync(string userId);
}