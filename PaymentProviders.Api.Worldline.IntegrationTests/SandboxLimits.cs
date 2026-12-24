namespace PaymentProviders.Api.Worldline.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the account as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "A refund is possible only once the acquirer has processed the capture, which happens after the test run has ended.",
			"POST /payments/{paymentId}/refund");

		Add(reasons, "Needs a payment that an acquirer or a payer moved to a later status than a test can reach in one run.",
			"POST /payments/{paymentId}/complete",
			"POST /payments/{paymentId}/subsequent",
			"POST /payments/{paymentId}/authorization-additional-data",
			"POST /payments/{paymentId}/increment-authorization");

		Add(reasons, "Needs a payment product the sandbox account has to be enabled for (iDEAL directory, card networks, Apple Pay).",
			"GET /products/{paymentProductId}/directory",
			"GET /products/{paymentProductId}/networks",
			"POST /products/{paymentProductId}/sessions",
			"GET /productgroups/{paymentProductGroupId}");

		Add(reasons, "Needs SEPA direct debit enabled for the account and a customer who signed a mandate.",
			"POST /mandates",
			"GET /mandates/{uniqueMandateReference}",
			"POST /mandates/{uniqueMandateReference}/block",
			"POST /mandates/{uniqueMandateReference}/revoke",
			"POST /mandates/{uniqueMandateReference}/unblock");

		Add(reasons, "Needs batch processing enabled for the account.",
			"POST /merchant-batches",
			"GET /merchant-batches/{merchantBatchReference}",
			"POST /merchant-batches/{merchantBatchReference}/process",
			"GET /merchant-batches/{merchantBatchReference}/reports/payments");

		Add(reasons, "Needs an account enabled for payouts and a settled balance.",
			"POST /payouts",
			"GET /payouts/{payoutId}");

		Add(reasons, "Needs an account enabled for tokenization and a card that a payer saved.",
			"POST /tokens",
			"GET /tokens/{tokenId}",
			"DELETE /tokens/{tokenId}",
			"POST /tokens/importCofSeries",
			"GET /detokenize/payments",
			"GET /detokenize/tokens",
			"POST /detokenize/csr");

		Add(reasons, "Needs an account enabled for dynamic currency conversion or surcharging.",
			"POST /services/dccrate",
			"POST /services/surchargecalculation");

		Add(reasons, "Sends an e-mail to a recipient, which a test must not do.",
			"POST /paymentlinks/{paymentLinkId}/share");

		Add(reasons, "Needs a mobile client SDK that starts the session.",
			"POST /sessions");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
