using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateResponse
{
    /// <summary>An alias for the mandate. This can be used to visually represent the mandate. Do not include any unmasked sensitive data in the alias. If this field is not provided the masked IBAN of the customer is used.</summary>
    [JsonProperty("alias")]
    public string? Alias { get; set; }

    /// <summary>Customer object containing customer specific outputs.</summary>
    [JsonProperty("customer")]
    public MandateCustomerResponse? Customer { get; set; }

    /// <summary>The unique identifier of a customer</summary>
    [JsonProperty("customerReference")]
    public string? CustomerReference { get; set; }

    /// <summary>The mandate PDF in base64 encoded string</summary>
    [JsonProperty("mandatePdf")]
    public string? MandatePdf { get; set; }

    /// <summary>Specifies whether the mandate is for one-off or recurring payments. Possible values are: UNIQUE RECURRING</summary>
    [JsonProperty("recurrenceType")]
    public string? RecurrenceType { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The unique identifier of the mandate</summary>
    [JsonProperty("uniqueMandateReference")]
    public string? UniqueMandateReference { get; set; }
}
