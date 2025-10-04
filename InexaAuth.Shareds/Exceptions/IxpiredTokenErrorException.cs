namespace InexaAuth.Shareds.Exceptions;

public class IxpiredTokenErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 498;
}