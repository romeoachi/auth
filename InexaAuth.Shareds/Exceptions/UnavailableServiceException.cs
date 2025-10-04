namespace InexaAuth.Shareds.Exceptions;

public class UnavailableServiceException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 503;
}