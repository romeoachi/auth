namespace InexaAuth.Shareds.Exceptions;

public sealed class ApiException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status { get => 500; }
}