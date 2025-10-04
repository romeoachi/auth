namespace InexaAuth.Shareds.Exceptions;

public class NotImplementedErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 501;
}
