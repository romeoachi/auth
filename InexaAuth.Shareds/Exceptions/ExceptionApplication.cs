using InexaAuth.Shareds.Loggins.Context;

namespace InexaAuth.Shareds.Exceptions;
public abstract class ExceptionApplication : Exception
{
	public abstract int Status { get; }

	public ExceptionApplication(string title, string description)
	{
		RequestContext.Set("ErrorCode", Status);
		RequestContext.Set("Title", title);
		RequestContext.Set("ErrorMessage", description);
	}

}