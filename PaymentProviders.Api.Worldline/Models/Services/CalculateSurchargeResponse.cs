using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CalculateSurchargeResponse
{
    /// <summary>List of surcharge calculations matching the bin and paymentProductId if supplied</summary>
    [JsonProperty("surcharges")]
    public List<Surcharge>? Surcharges { get; set; }
}
