namespace PaymentProviders.Api.Worldline;

/// <summary>The outcome of a Worldline call that answers with a body.</summary>
public class WorldlineResponse<T> : WorldlineResponse
{
	/// <summary>The parsed body of a successful call; empty when Worldline answered without one.</summary>
	public T? Value { get; set; }
}
