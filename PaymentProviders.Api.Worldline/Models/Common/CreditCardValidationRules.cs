using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreditCardValidationRules
{
    /// <summary>Determines whether the Card Verification Value must be provided for existing tokens. This option overrides the payment method configuration for the session.</summary>
    [JsonProperty("cvvMandatoryForExistingToken")]
    public bool? CvvMandatoryForExistingToken { get; set; }

    /// <summary>Determines whether the Card Verification Value must be provided for new tokens. This option overrides the payment method configuration for the session.</summary>
    [JsonProperty("cvvMandatoryForNewToken")]
    public bool? CvvMandatoryForNewToken { get; set; }
}
