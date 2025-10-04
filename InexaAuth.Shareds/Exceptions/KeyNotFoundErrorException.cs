namespace InexaAuth.Shareds.Exceptions;

public class KeyNotFoundErrorException(string title, string description) : NotFoundErrorException(title, description)
{
}