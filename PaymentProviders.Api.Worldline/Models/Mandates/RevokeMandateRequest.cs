using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RevokeMandateRequest
{
    /// <summary>The reason for revoking the mandate. Possible values are: receivedFinal userAction obsolescence refused revocationAskedByDebitor revocationAskedByCreditor deletionAskedByDebitor deletionAskedByCreditor Refer to the support page to determine if the property is applicable.</summary>
    [JsonProperty("revocationReason")]
    public string? RevocationReason { get; set; }
}
