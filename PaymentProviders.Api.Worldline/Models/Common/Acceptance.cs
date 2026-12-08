using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Acceptance
{
    /// <summary>Worldline application identifier used to transmit the authorization request. This data is transmitted as provided in the authorization request and in the response. It is named ITP (Terminal Application Identification at the Point of Acceptance) in the CB2A protocol.</summary>
    [JsonProperty("acceptanceSystemApplicationId")]
    public string? AcceptanceSystemApplicationId { get; set; }

    /// <summary>It is the authorization processing date and time of the transaction.</summary>
    [JsonProperty("authorizationDate")]
    public string? AuthorizationDate { get; set; }

    /// <summary>Identifier shared with the acquirer during the authorization process. For example, this reference data could be sent by the acquirer in the authorization response, then sent (unchanged) in a subsequent authorization reversal message, to the extent that the acquirer is able to match a reversal message to the associated response message.</summary>
    [JsonProperty("authorizationMessageReference")]
    public string? AuthorizationMessageReference { get; set; }
}
