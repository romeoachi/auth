namespace InexaAuth.Shareds.CurrentUsers;

public interface ICurrentUserService
{
	string Email { get; }
	bool IsAuthenticated { get; }
}
