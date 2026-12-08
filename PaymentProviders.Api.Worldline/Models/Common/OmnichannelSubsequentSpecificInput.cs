using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class OmnichannelSubsequentSpecificInput
{
    /// <summary>Merchants may optionally include a user identifier to indicate which person within their organization initiated this request, enabling detailed audit trails and transaction accountability. If not provided, the field defaults to the merchant ID.</summary>
    [JsonProperty("operatorId")]
    public string? OperatorId { get; set; }
}
