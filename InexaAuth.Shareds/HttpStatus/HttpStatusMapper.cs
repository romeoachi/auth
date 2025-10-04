namespace InexaAuth.Shareds.HttpStatus;

public static class HttpStatusMapper
{
	public static int MapToHttpStatus(int status)
	{
		return status switch
		{
			9401 => 409,
			9402 => 403,
			9403 => 404,
			_ => status >= 100 && status < 600 ? status : 500
		};
	}
}

