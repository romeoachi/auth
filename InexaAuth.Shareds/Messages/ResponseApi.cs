using System.ComponentModel.DataAnnotations;

namespace InexaAuth.Shareds.Messages;

public class ResponseApi<T>
{
	[Required] public int Status { get; init; }
	[Required] public T? Payload { get; init; }
	[Required] public bool Success { get; init; } = false;
	[Required] public DateTimeOffset Timestamp { get; init; }
	public string? CorrelationId { get; init; }

	private ResponseApi() => Timestamp = DateTimeOffset.UtcNow;

	public static ResponseApi<T> Ok(T data, int status, string? correlationId = null)
	{
		return new ResponseApi<T>
		{
			Status = status,
			Payload = data,
			Success = true,
			CorrelationId = correlationId
		};
	}

	public static ResponseApi<T> Fail(T error, int status, string? correlationId = null)
	{
		return new ResponseApi<T>
		{
			Status = status,
			Payload = error,
			CorrelationId = correlationId
		};
	}
}
