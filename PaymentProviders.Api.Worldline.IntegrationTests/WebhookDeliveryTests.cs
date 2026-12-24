using PaymentProviders.Api.Worldline.Webhooks;

namespace PaymentProviders.Api.Worldline.IntegrationTests;

/// <summary>
/// Real webhooks Worldline sends. Worldline is told the webhook address in the Merchant Portal, so the test asks it
/// to send a test webhook to the address of the webhook inbox, see <see cref="WebhookInbox"/>. Skipped when no inbox is
/// configured. The delivery is read, and its signature is checked when the webhook key of the account is configured.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Listen()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectAsync("worldline");
	}

	[TearDown]
	public async Task Stop()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task TestWebhook_IsDeliveredAndRead()
	{
		var sent = await Api.Webhooks.SendTestWebhookAsync(new SendTestRequest { Url = _inbox.Url });
		Assert.That(sent.IsSuccess, Is.True, Describe(sent));

		var delivery = await _inbox.WaitForAsync(candidate => Read(candidate.Text) != null, Delivery, "the test webhook");

		var received = Read(delivery.Text)!;
		Assert.That(received.Type, Is.Not.Empty);

		if (WorldlineTestConfig.WebhookKeyId != null && WorldlineTestConfig.WebhookSecret != null)
		{
			var verifier = new WorldlineWebhookVerifier(new Dictionary<string, string> { [WorldlineTestConfig.WebhookKeyId] = WorldlineTestConfig.WebhookSecret });
			Assert.That(verifier.Verify(delivery.Header("X-GCS-KeyId"), delivery.Header("X-GCS-Signature"), delivery.Text), Is.True,
				"The signature of the delivery does not match.");
		}
	}

	private static WorldlineWebhookEvent? Read(string body)
	{
		try
		{
			var received = WorldlineWebhookVerifier.Parse(body);
			return string.IsNullOrEmpty(received.Type) ? null : received;
		}
		catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or ArgumentException)
		{
			return null;
		}
	}
}
