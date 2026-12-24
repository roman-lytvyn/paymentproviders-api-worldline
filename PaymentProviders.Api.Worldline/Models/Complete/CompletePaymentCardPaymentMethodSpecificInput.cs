using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CompletePaymentCardPaymentMethodSpecificInput
{
    [JsonProperty("card")]
    public CardWithoutCvv? Card { get; set; }
}
