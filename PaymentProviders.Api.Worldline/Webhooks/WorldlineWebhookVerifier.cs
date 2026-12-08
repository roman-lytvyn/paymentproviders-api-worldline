using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Webhooks;

/// <summary>
/// Checks a webhook: the <c>X-GCS-Signature</c> header holds the base64 HMAC-SHA256 of the request body made with the
/// webhook secret of the key named by <c>X-GCS-KeyId</c>.
/// </summary>
public class WorldlineWebhookVerifier
{
	private readonly IReadOnlyDictionary<string, byte[]> _secrets;

	/// <param name="secrets">Webhook secret by key ID, as shown in the Merchant Portal.</param>
	public WorldlineWebhookVerifier(IReadOnlyDictionary<string, string> secrets)
	{
		// An empty secret would produce a signature anyone can compute.
		if (secrets == null || secrets.Count == 0 || secrets.Values.Any(string.IsNullOrWhiteSpace))
			throw new ArgumentException("A webhook secret is required.", nameof(secrets));

		_secrets = secrets.ToDictionary(pair => pair.Key, pair => Encoding.UTF8.GetBytes(pair.Value));
	}

	/// <summary>Checks a webhook.</summary>
	/// <param name="keyId">Value of the <c>X-GCS-KeyId</c> header.</param>
	/// <param name="signature">Value of the <c>X-GCS-Signature</c> header.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? keyId, string? signature, string? body)
	{
		if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(signature) || string.IsNullOrEmpty(body) || !_secrets.TryGetValue(keyId!, out var secret))
			return false;

		using var hmac = new HMACSHA256(secret);
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(body!)));
		return FixedTimeEquals(expected, signature!.Trim());
	}

	/// <summary>Reads the event of a webhook.</summary>
	public static WorldlineWebhookEvent Parse(string body) =>
		JsonConvert.DeserializeObject<WorldlineWebhookEvent>(body, WorldlineTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no webhook.", nameof(body));

	private static bool FixedTimeEquals(string left, string right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
