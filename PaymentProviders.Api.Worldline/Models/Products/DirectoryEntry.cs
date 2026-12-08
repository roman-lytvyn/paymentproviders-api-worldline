using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class DirectoryEntry
{
    /// <summary>Deprecated. Unique ID of the issuing bank of the customer</summary>
    [Obsolete("Deprecated by Worldline.")]
    [JsonProperty("issuerId")]
    public string? IssuerId { get; set; }

    /// <summary>To be used to sort the issuers. short - These issuers should be presented at the top of the list long - These issuers should be presented after the issuers marked as short Note this is only filled if supported by the payment product. Currently only iDeal (809) support this. Sorting within the groups should be done alphabetically</summary>
    [JsonProperty("issuerList")]
    public string? IssuerList { get; set; }

    /// <summary>Name of the issuing bank as it should be presented to the customer</summary>
    [JsonProperty("issuerName")]
    public string? IssuerName { get; set; }
}
