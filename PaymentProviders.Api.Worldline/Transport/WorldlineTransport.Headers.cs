using System.Net;

namespace PaymentProviders.Api.Worldline.Transport;

internal sealed partial class WorldlineTransport
{
	public IDictionary<string, string> Headers(WorldlineRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (requestOptions?.IdempotenceKey != null)
			headers["X-GCS-Idempotence-Key"] = requestOptions.IdempotenceKey;
		return headers;
	}

	private static WorldlineError ParseError(string? body, HttpStatusCode status)
	{
		var json = ReadObject(body);
		if (json?["errorId"] == null && json?["errors"] == null)
			return new WorldlineError { Status = (int)status, Detail = string.IsNullOrWhiteSpace(body) ? status.ToString() : body };

		var error = json.ToObject<WorldlineError>(Newtonsoft.Json.JsonSerializer.Create(JsonSettings)) ?? new WorldlineError();
		error.Status = (int)status;
		return error;
	}

	private static WorldlineError Unreadable(string message) => new() { Detail = message };
}
