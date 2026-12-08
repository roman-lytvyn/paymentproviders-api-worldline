using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreateMandateWithReturnUrl
{
    /// <summary>An alias for the mandate. This can be used to visually represent the mandate. Do not include any unmasked sensitive data in the alias. If this field is not provided the masked IBAN of the customer is used.</summary>
    [JsonProperty("alias")]
    public string? Alias { get; set; }

    /// <summary>Customer object containing customer specific inputs. Required for Create mandate and Create payment calls.</summary>
    [JsonProperty("customer")]
    public MandateCustomer? Customer { get; set; }

    /// <summary>The unique identifier of a customer</summary>
    [JsonProperty("customerReference")]
    public string? CustomerReference { get; set; }

    /// <summary>The language code of the customer. ISO 639-1, possible values are: de en es fr it nl si sk sv</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>Specifies whether the mandate is for one-off or recurring payments. Possible values are: UNIQUE RECURRING</summary>
    [JsonProperty("recurrenceType")]
    public string? RecurrenceType { get; set; }

    /// <summary>Return URL to use if the mandate signing requires redirection. Required for S2S Create Payment if and only if the signatureType is &amp;quot;SMS&amp;quot; or &amp;quot;AIS&amp;quot;.</summary>
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <summary>Specifies whether the mandate is unsigned, signed by SMS or tick box. Possible values are: UNSIGNED SMS TICK_BOX AIS Not all signature types are applicable to all merchants. Please visit the support page to determine the applicable signature types.</summary>
    [JsonProperty("signatureType")]
    public string? SignatureType { get; set; }

    /// <summary>The unique identifier of the mandate</summary>
    [JsonProperty("uniqueMandateReference")]
    public string? UniqueMandateReference { get; set; }
}
