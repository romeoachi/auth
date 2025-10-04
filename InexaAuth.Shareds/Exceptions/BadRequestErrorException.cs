namespace InexaAuth.Shareds.Exceptions;

public class BadRequestErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status { get => 400; }
}