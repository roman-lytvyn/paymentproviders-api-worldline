using System.Reflection;
using PaymentProviders.Api.Worldline.Models;

namespace PaymentProviders.Api.Worldline.UnitTests;

public class ValueSetTests
{
	[Test]
	public void WebhookEvents_AreDistinctAndNamedAfterTheirKind()
	{
		var events = Constants(typeof(WebhookEvents));

		Assert.That(events, Is.Unique);
		Assert.That(events, Has.All.Matches<string>(value => value.StartsWith("payment.") || value.StartsWith("refund.") || value.StartsWith("payout.")));
		Assert.That(events, Does.Contain("payment.paid"));
	}

	[Test]
	public void StatusConstants_CarryTheValueOfTheApi()
	{
		Assert.That(PaymentStatus.PendingCapture, Is.EqualTo("PENDING_CAPTURE"));
		Assert.That(PayoutStatus.AccountCredited, Is.EqualTo("ACCOUNT_CREDITED"));
		Assert.That(AuthorizationMode.PreAuthorization, Is.EqualTo("PRE_AUTHORIZATION"));
		Assert.That(FraudAdvice.NoAdvice, Is.EqualTo("no-advice"));
	}

	private static string[] Constants(Type type) =>
		type.GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!).ToArray();
}
