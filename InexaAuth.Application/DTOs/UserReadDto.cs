// UserCreateDto.cs
namespace InexaAuth.Application.DTOs;
public class UserReadDto
{
	public string Id { get; set; } = default!;
	public string Email { get; set; } = default!;
	public string UserName { get; set; } = default!;
	public string FullName { get; set; } = default!;
	public bool IsRoot { get; set; }
	public bool TwoFactorEnabled { get; set; }
}
