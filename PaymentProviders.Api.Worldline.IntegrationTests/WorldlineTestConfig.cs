using System.Text.Json;

namespace PaymentProviders.Api.Worldline.IntegrationTests;

/// <summary>
/// Settings of the Worldline sandbox account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>WORLDLINE_KEY_FILE</c> and holds the
/// members named in brackets:
/// <list type="bullet">
/// <item><c>WORLDLINE_API_KEY_ID</c> [<c>apiKeyId</c>] - the identifier of an API key pair of the Worldline pre-production Merchant Portal.</item>
/// <item><c>WORLDLINE_SECRET_API_KEY</c> [<c>secretApiKey</c>] - the secret key of the pair.</item>
/// <item><c>WORLDLINE_MERCHANT_ID</c> [<c>merchantId</c>] - the merchant ID (PSPID) of the account.</item>
/// <item><c>WORLDLINE_WEBHOOK_KEY_ID</c> [<c>webhookKeyId</c>] - optional: the ID of the webhook key of the account, to check the signature of deliveries.</item>
/// <item><c>WORLDLINE_WEBHOOK_SECRET</c> [<c>webhookSecret</c>] - optional: the secret of that webhook key.</item>
/// </list>
/// </summary>
public static class WorldlineTestConfig
{
	public static string? ApiKeyId => Read("WORLDLINE_API_KEY_ID", "apiKeyId");

	public static string? SecretApiKey => Read("WORLDLINE_SECRET_API_KEY", "secretApiKey");

	public static string? MerchantId => Read("WORLDLINE_MERCHANT_ID", "merchantId");

	public static string? WebhookKeyId => Read("WORLDLINE_WEBHOOK_KEY_ID", "webhookKeyId");

	public static string? WebhookSecret => Read("WORLDLINE_WEBHOOK_SECRET", "webhookSecret");

	public static bool IsComplete => ApiKeyId != null && SecretApiKey != null && MerchantId != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("WORLDLINE_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
