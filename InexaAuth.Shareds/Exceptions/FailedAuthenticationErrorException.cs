namespace InexaAuth.Shareds.Exceptions;

public class FailedAuthenticationErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 406;
}