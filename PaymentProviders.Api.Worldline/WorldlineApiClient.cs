using PaymentProviders.Api.Core;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline;

/// <summary>
/// Entry point of the Worldline Direct API (also used by Ingenico Connect merchants). Each resource is a property
/// with its operations; every call returns a <see cref="WorldlineResponse{T}"/> and never throws for API errors.
/// Create it once and share it.
/// </summary>
public sealed partial class WorldlineApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Credentials and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public WorldlineApiClient(WorldlineApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ApiKeyId) || string.IsNullOrWhiteSpace(settings.SecretApiKey) || string.IsNullOrWhiteSpace(settings.MerchantId))
			throw new ArgumentException("The API key ID, the secret API key and the merchant ID are required.", nameof(settings));

		var handler = innerHandler ?? new HttpClientHandler();
		if (logger != null)
			handler = new HttpLoggingHandler(logger, handler);

		var signed = new WorldlineSigningHandler(settings.ApiKeyId, settings.SecretApiKey, handler);
		var address = settings.ResolveBaseUrl().TrimEnd('/') + "/v2/" + Uri.EscapeDataString(settings.MerchantId);
		var client = new HttpClient(signed, false) { BaseAddress = new Uri(address) };
		client.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Worldline", typeof(WorldlineApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			client.Timeout = settings.Timeout.Value;

		CreateServices(new WorldlineTransport(settings, _ => client));
	}

	/// <summary>Creates a client for the pre-production platform, or for the live one when asked.</summary>
	/// <param name="apiKeyId">Identifier of the API key pair.</param>
	/// <param name="secretApiKey">Secret API key of the pair.</param>
	/// <param name="merchantId">Your merchant ID (PSPID).</param>
	/// <param name="environment">One of <see cref="WorldlineEnvironment"/>; the sandbox when omitted.</param>
	public static WorldlineApiClient Create(string apiKeyId, string secretApiKey, string merchantId, string environment = WorldlineEnvironment.Sandbox) =>
		new(new WorldlineApiSettings { ApiKeyId = apiKeyId, SecretApiKey = secretApiKey, MerchantId = merchantId, Environment = environment });
}
