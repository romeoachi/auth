namespace InexaAuth.Shareds.Exceptions;

public sealed class NotFoundUserException : NotFoundErrorException
{
	private NotFoundUserException(string title, string description) : base(title, description)
	{
	}

	public static NotFoundUserException Fail(string title, string description)
	{
		return new NotFoundUserException(title, description);
	}
}