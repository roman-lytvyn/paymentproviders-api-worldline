using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct11SpecificInput
{
    /// <summary>Indicates whether to skip the email validation for the payment. When set to true, the email validation will be skipped.</summary>
    [JsonProperty("skipEmailValidation")]
    public bool? SkipEmailValidation { get; set; }
}
