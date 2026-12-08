using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct5407SpecificInput
{
    /// <summary>Object containing the auto capture configuration for the payment.</summary>
    [JsonProperty("paymentProduct5407AutoCapture")]
    public PaymentProduct5407AutoCapture? PaymentProduct5407AutoCapture { get; set; }
}
