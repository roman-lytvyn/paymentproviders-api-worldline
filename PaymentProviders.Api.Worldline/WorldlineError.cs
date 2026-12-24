using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline;

/// <summary>The error Worldline returned.</summary>
public class WorldlineError
{
	[JsonProperty("errorId")]
	public string? ErrorId { get; set; }

	[JsonProperty("errors")]
	public List<WorldlineErrorDetail>? Errors { get; set; }

	/// <summary>HTTP status of the answer.</summary>
	public int? Status { get; set; }

	/// <summary>Text of the answer when it is not a Worldline error.</summary>
	public string? Detail { get; set; }

	public override string ToString()
	{
		if (Errors == null || Errors.Count == 0)
			return Detail ?? Status?.ToString() ?? "";

		return string.Join("; ", Errors.Select(error => error.ToString()));
	}
}

/// <summary>One reason a call failed.</summary>
public class WorldlineErrorDetail
{
	[JsonProperty("errorCode")]
	public string? ErrorCode { get; set; }

	[JsonProperty("category")]
	public string? Category { get; set; }

	[JsonProperty("code")]
	public string? Code { get; set; }

	[JsonProperty("httpStatusCode")]
	public int? HttpStatusCode { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	/// <summary>The field of the request the error is about.</summary>
	[JsonProperty("propertyName")]
	public string? PropertyName { get; set; }

	[JsonProperty("retriable")]
	public bool? Retriable { get; set; }

	public override string ToString()
	{
		var text = $"{Code} {Message}".Trim();
		return PropertyName == null ? text : $"{text} ({PropertyName})";
	}
}
