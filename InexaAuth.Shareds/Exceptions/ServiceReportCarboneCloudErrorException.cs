namespace InexaAuth.Shareds.Exceptions;

public class ServiceReportCarboneCloudErrorException(string title, string description) : ExceptionApplication(title, description)
{
	public override int Status => 500;
}