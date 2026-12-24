using System.Reflection;
using PaymentProviders.Api.Worldline.Models;

namespace PaymentProviders.Api.Worldline.IntegrationTests;

/// <summary>
/// The event types of <see cref="WebhookEvents"/> no test can have delivered, each with the reason. Worldline sends a
/// dummy event on request only, see <see cref="WebhookDeliveryTests"/>; the other events follow a payment, refund or
/// payout that needs a payer or a settled balance.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The events the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = Array.Empty<string>();

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var type in LibraryEvents().Except(Delivered))
			reasons[type] = Reason(type);
		return reasons;
	}

	private static string Reason(string type)
	{
		if (type.StartsWith("payout.", StringComparison.Ordinal))
			return "Follows a payout, which needs an account enabled for payouts and a settled balance.";
		if (type.StartsWith("refund.", StringComparison.Ordinal))
			return "Follows a refund of a captured payment, which is sent on the schedule of the acquirer and not on request.";
		return "Follows a payment status change that a payer causes at the hosted checkout page, or the acquirer causes later.";
	}

	/// <summary>Every event constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryEvents() =>
		typeof(WebhookEvents).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
