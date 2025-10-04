namespace InexaAuth.Shareds.Exceptions;

public sealed class AlreadyUsedTokenErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status { get => 226; }
}