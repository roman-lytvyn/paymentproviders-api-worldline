using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreditCardSpecificInputHostedTokenization
{
    [JsonProperty("validationRules")]
    public CreditCardValidationRules? ValidationRules { get; set; }

    /// <summary>This array contains the payment product identifiers representing the brands. For co-badged cards, this displays their available brands in the order defined by this array.</summary>
    [JsonProperty("paymentProductPreferredOrder")]
    public List<long>? PaymentProductPreferredOrder { get; set; }
}
