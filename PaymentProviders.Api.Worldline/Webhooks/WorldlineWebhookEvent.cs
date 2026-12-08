using Newtonsoft.Json;
using PaymentProviders.Api.Worldline.Models;

namespace PaymentProviders.Api.Worldline.Webhooks;

/// <summary>A webhook sent by Worldline. Exactly one of the objects is set, the one named by <see cref="Type"/>.</summary>
public class WorldlineWebhookEvent
{
	[JsonProperty("apiVersion")]
	public string? ApiVersion { get; set; }

	[JsonProperty("created")]
	public string? Created { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("merchantId")]
	public string? MerchantId { get; set; }

	/// <summary>Kind of the event, for example <c>payment.paid</c>.</summary>
	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("payment")]
	public PaymentResponse? Payment { get; set; }

	[JsonProperty("refund")]
	public RefundResponse? Refund { get; set; }

	[JsonProperty("payout")]
	public PayoutResponse? Payout { get; set; }

	[JsonProperty("token")]
	public TokenResponse? Token { get; set; }

	[JsonProperty("paymentLink")]
	public PaymentLinkResponse? PaymentLink { get; set; }

	[JsonProperty("directBatch")]
	public GetBatchStatusResponse? DirectBatch { get; set; }
}
