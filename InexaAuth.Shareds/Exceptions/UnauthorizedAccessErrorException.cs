namespace InexaAuth.Shareds.Exceptions;

public class UnauthorizedAccessErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 401;
}