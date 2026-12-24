namespace PaymentProviders.Api.Worldline;

/// <summary>Where the client sends its calls.</summary>
public static class WorldlineEnvironment
{
	/// <summary>Pre-production platform; payments made there are not real.</summary>
	public const string Sandbox = "sandbox";

	/// <summary>Live platform.</summary>
	public const string Live = "live";
}
