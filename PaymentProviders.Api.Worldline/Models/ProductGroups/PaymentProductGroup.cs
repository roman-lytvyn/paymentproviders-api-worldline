using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductGroup
{
    [JsonProperty("accountOnFile")]
    public AccountOnFile? AccountOnFile { get; set; }

    /// <summary>Deprecated: field is replaced by displayHintsList</summary>
    [JsonProperty("displayHints")]
    public PaymentProductDisplayHints? DisplayHints { get; set; }

    /// <summary>List of display hints</summary>
    [JsonProperty("displayHintsList")]
    public List<PaymentProductDisplayHints>? DisplayHintsList { get; set; }

    /// <summary>The ID of the payment product group in our system</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
