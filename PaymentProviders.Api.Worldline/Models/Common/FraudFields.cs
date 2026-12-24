using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class FraudFields
{
    /// <summary>Additional black list input</summary>
    [JsonProperty("blackListData")]
    public string? BlackListData { get; set; }

    [JsonProperty("customerIpAddress")]
    public string? CustomerIpAddress { get; set; }

    /// <summary>List of product categories that are being purchased.</summary>
    [JsonProperty("productCategories")]
    public List<string>? ProductCategories { get; set; }
}
