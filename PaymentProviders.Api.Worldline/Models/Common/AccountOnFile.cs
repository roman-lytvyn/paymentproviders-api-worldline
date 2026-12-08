using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AccountOnFile
{
    [JsonProperty("attributes")]
    public List<AccountOnFileAttribute>? Attributes { get; set; }

    /// <summary>Object containing information for the client on how best to display this field</summary>
    [JsonProperty("displayHints")]
    public AccountOnFileDisplayHints? DisplayHints { get; set; }

    /// <summary>ID of the token</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }
}
