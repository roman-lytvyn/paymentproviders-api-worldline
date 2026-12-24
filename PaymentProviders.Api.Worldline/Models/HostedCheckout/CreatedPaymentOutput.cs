using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreatedPaymentOutput
{
    /// <summary>This object holds the properties related to the payment.</summary>
    [JsonProperty("payment")]
    public PaymentResponse? Payment { get; set; }

    [JsonProperty("paymentStatusCategory")]
    public string? PaymentStatusCategory { get; set; }
}
