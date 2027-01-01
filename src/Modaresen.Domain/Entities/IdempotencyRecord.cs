using System;

namespace Modaresen.Domain.Entities;

public class IdempotencyRecord
{
	public string Key { get; private set; } = string.Empty;


	public string Method { get; private set; } = string.Empty;


	public string Path { get; private set; } = string.Empty;


	public int StatusCode { get; private set; }

	public string ResponseBody { get; private set; } = string.Empty;


	public DateTimeOffset CreatedAt { get; private set; }

	public bool IsComplete => StatusCode != 0;

	private IdempotencyRecord()
	{
	}

	public static IdempotencyRecord Start(string key, string method, string path)
	{
		return new IdempotencyRecord
		{
			Key = key,
			Method = method,
			Path = path,
			StatusCode = 0,
			CreatedAt = DateTimeOffset.UtcNow
		};
	}

	public void Complete(int statusCode, string responseBody)
	{
		StatusCode = statusCode;
		ResponseBody = responseBody;
	}
}
