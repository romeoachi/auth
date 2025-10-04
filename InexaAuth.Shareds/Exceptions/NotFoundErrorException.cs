namespace InexaAuth.Shareds.Exceptions;

public class NotFoundErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 404;
}
