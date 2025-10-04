namespace InexaAuth.Shareds.Exceptions;

public class BadSettingsErrorException(string title, string description) : BadRequestErrorException(title, description)
{
}