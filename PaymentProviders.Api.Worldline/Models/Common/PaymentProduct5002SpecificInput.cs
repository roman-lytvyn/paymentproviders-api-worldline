using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5002SpecificInput
{
    [JsonProperty("checkoutResponseSignature")]
    public string? CheckoutResponseSignature { get; set; }

    [JsonProperty("creditCardBrand")]
    public string? CreditCardBrand { get; set; }
}
