namespace PaymentProviders.Api.Worldline;

/// <summary>Connection settings of a <see cref="WorldlineApiClient"/>.</summary>
public class WorldlineApiSettings
{
	/// <summary>Identifier of the API key pair, from the Merchant Portal.</summary>
	public string ApiKeyId { get; set; } = "";

	/// <summary>Secret API key of the pair; it signs every request and is never sent.</summary>
	public string SecretApiKey { get; set; } = "";

	/// <summary>Your merchant ID (PSPID), the first part of every address.</summary>
	public string MerchantId { get; set; } = "";

	/// <summary>One of <see cref="WorldlineEnvironment"/>. Chooses the address when <see cref="BaseUrl"/> is not set.</summary>
	public string Environment { get; set; } = WorldlineEnvironment.Sandbox;

	/// <summary>Address of the platform, without the version and the merchant ID. Set it to reach another environment.</summary>
	public string? BaseUrl { get; set; }

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }

	internal string ResolveBaseUrl() =>
		BaseUrl ?? (Environment == WorldlineEnvironment.Live
			? "https://payment.direct.worldline-solutions.com"
			: "https://payment.preprod.direct.worldline-solutions.com");
}
