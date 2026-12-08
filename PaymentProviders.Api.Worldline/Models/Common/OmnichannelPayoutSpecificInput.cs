using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class OmnichannelPayoutSpecificInput
{
    /// <summary>Merchants may optionally include a user identifier to indicate which person within their organization initiated this request, enabling detailed audit trails and transaction accountability. If not provided, the field defaults to the merchant ID.</summary>
    [JsonProperty("operatorId")]
    public string? OperatorId { get; set; }

    /// <summary>The Payment Id of the transaction (either in-store or online), from which you request to make a refund.</summary>
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }
}
