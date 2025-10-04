namespace InexaAuth.Shareds.Exceptions;

public class EmailSendingErrorException(string title, string description) : UnavailableServiceException(title, description)
{
}