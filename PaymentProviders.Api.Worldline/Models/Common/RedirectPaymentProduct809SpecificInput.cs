using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct809SpecificInput
{
    /// <summary>Deprecated. Unique ID of the issuing bank of the customer</summary>
    [Obsolete("Deprecated by Worldline.")]
    [JsonProperty("issuerId")]
    public string? IssuerId { get; set; }
}
