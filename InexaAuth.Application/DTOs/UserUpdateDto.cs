// UserCreateDto.cs
namespace InexaAuth.Application.DTOs;
public class UserUpdateDto
{
	public string? FullName { get; set; }
	public string? Password { get; set; }
	public string? RoleId { get; set; }
}
