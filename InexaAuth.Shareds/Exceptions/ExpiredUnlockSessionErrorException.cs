namespace InexaAuth.Shareds.Exceptions;
public class ExpiredUnlockSessionErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 9401;
}

