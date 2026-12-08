using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5500SpecificOutput
{
    /// <summary>The reference to be used during Multibanco payment for reconciliation matter</summary>
    [JsonProperty("entityId")]
    public string? EntityId { get; set; }

    /// <summary>The end date of the payment validity</summary>
    [JsonProperty("paymentEndDate")]
    public string? PaymentEndDate { get; set; }

    /// <summary>The reference to be used within the Multibanco network to confirm the payment</summary>
    [JsonProperty("paymentReference")]
    public string? PaymentReference { get; set; }

    /// <summary>The start date of the payment validity</summary>
    [JsonProperty("paymentStartDate")]
    public string? PaymentStartDate { get; set; }
}
