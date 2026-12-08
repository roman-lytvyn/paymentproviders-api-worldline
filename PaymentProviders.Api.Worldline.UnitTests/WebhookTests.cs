using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Worldline.Webhooks;

namespace PaymentProviders.Api.Worldline.UnitTests;

public class WebhookTests
{
	private const string Body = """{"apiVersion":"v1","id":"evt-1","merchantId":"m","type":"payment.paid","payment":{"id":"pay-1","status":"PAID"}}""";

	private static string Sign(string secret)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
		return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(Body)));
	}

	private static WorldlineWebhookVerifier Verifier() =>
		new(new Dictionary<string, string> { ["key-1"] = "secret-1" });

	[Test]
	public void AcceptsASignedWebhookAndReadsIt()
	{
		Assert.That(Verifier().Verify("key-1", Sign("secret-1"), Body), Is.True);

		var webhook = WorldlineWebhookVerifier.Parse(Body);
		Assert.That(webhook.Type, Is.EqualTo("payment.paid"));
		Assert.That(webhook.Payment!.Id, Is.EqualTo("pay-1"));
	}

	[Test]
	public void RejectsAChangedUnsignedOrUnknownKeyWebhook()
	{
		Assert.That(Verifier().Verify("key-1", Sign("secret-1"), Body + " "), Is.False);
		Assert.That(Verifier().Verify("key-1", Sign("other"), Body), Is.False);
		Assert.That(Verifier().Verify("key-2", Sign("secret-1"), Body), Is.False);
		Assert.That(Verifier().Verify("key-1", null, Body), Is.False);
	}

	[Test]
	public void RefusesAnEmptySecret()
	{
		Assert.Throws<ArgumentException>(() => new WorldlineWebhookVerifier(new Dictionary<string, string> { ["k"] = "" }));
		Assert.Throws<ArgumentException>(() => new WorldlineWebhookVerifier(new Dictionary<string, string>()));
	}
}
