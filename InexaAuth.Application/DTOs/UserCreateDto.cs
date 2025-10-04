namespace InexaAuth.Application.DTOs;
public class UserCreateDto
{
	public string Email { get; set; } = default!;
	public string UserName { get; set; } = default!;
	public string FullName { get; set; } = default!;
	public string Password { get; set; } = default!;
	public string? RoleId { get; set; }
}

