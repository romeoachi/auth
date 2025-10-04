namespace InexaAuth.Shareds.Exceptions;

public class UnProcessEntityException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 422;
}