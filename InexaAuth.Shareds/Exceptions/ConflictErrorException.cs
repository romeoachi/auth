namespace InexaAuth.Shareds.Exceptions;

public class ConflictErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 409;
}