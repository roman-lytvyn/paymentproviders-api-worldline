namespace PaymentProviders.Api.Worldline;

/// <summary>Headers of a single call.</summary>
public class WorldlineRequestOptions
{
	/// <summary>Sent as <c>X-GCS-Idempotence-Key</c>; a repeated call with the same key returns the first result.</summary>
	public string? IdempotenceKey { get; set; }
}
