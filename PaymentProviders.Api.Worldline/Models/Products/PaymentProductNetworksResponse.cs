using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductNetworksResponse
{
    /// <summary>Array containing network entries for a payment product. The strings that represent the networks in the array are identical to the strings that the payment product vendors use in their documentation. For instance: &amp;quot;Visa&amp;quot; for Apple Pay, and &amp;quot;VISA&amp;quot; for Google Pay.</summary>
    [JsonProperty("networks")]
    public List<string>? Networks { get; set; }
}
