using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Worldline.Models;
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

	[Test]
	public void ReadsTheObjectOfARefundEvent()
	{
		var body = """{"id":"evt-2","created":"2026-01-02T03:04:05.000Z","type":"refund.refunded","refund":{"id":"ref-1","status":"REFUNDED"}}""";

		var webhook = WorldlineWebhookVerifier.Parse(body);

		Assert.That(webhook.Type, Is.EqualTo(WebhookEvents.RefundRefunded));
		Assert.That(webhook.Created, Is.EqualTo("2026-01-02T03:04:05.000Z"));
		Assert.That(webhook.Refund!.Status, Is.EqualTo(RefundStatus.Refunded));
		Assert.That(webhook.Payment, Is.Null);
	}

	[Test]
	public void KeepsTheObjectOfAnEventTypeItDoesNotKnow()
	{
		var webhook = WorldlineWebhookVerifier.Parse("""{"type":"payment.something_new","payment":{"id":"pay-9","status":"PAID"}}""");

		Assert.That(webhook.Type, Is.EqualTo("payment.something_new"));
		Assert.That(webhook.Payment!.Status, Is.EqualTo(PaymentStatus.Paid));
	}

	[Test]
	public void ReadsAnEventWithoutAType()
	{
		var webhook = WorldlineWebhookVerifier.Parse("""{"id":"evt-3","merchantId":12345}""");

		Assert.That(webhook.Type, Is.Null);
		Assert.That(webhook.MerchantId, Is.EqualTo("12345"));
	}

	[Test]
	public void RefusesABodyWithoutAnObject()
	{
		Assert.Throws<ArgumentException>(() => WorldlineWebhookVerifier.Parse("null"));
	}
}
