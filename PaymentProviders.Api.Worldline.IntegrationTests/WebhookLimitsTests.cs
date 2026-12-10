namespace PaymentProviders.Api.Worldline.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryEventOfTheLibraryIsDeliveredOrHasAReason()
	{
		var covered = WebhookLimits.Delivered.Concat(WebhookLimits.Reasons.Keys);
		Assert.That(WebhookLimits.LibraryEvents().Where(type => !covered.Contains(type)), Is.Empty);
	}

	[Test]
	public void NoEventIsBothDeliveredAndLimited()
	{
		Assert.That(WebhookLimits.Delivered.Where(WebhookLimits.Reasons.ContainsKey), Is.Empty);
	}
}
