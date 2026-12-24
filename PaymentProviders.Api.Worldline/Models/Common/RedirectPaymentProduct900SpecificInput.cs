using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct900SpecificInput
{
    /// <summary>Display your customers in the Wero portal when you will capture the transaction. Mandatory only for requests in authorisation mode. Possible values: shipping - Upon shipping the order. delivery - Upon delivering the order. availability - As soon as the order is available. serviceFulfilment - Upon fulfilling the service. other - For any other use case.</summary>
    [JsonProperty("captureTrigger")]
    public string? CaptureTrigger { get; set; }
}
