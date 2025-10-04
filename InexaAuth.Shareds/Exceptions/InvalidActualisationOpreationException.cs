namespace InexaAuth.Shareds.Exceptions;

public class InvalidActualisationOpreationException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 400;
}