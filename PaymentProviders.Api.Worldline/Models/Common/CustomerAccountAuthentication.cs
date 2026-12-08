using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CustomerAccountAuthentication
{
    /// <summary>Data about the authentication procedure of the customer to their account with you</summary>
    [JsonProperty("data")]
    public string? Data { get; set; }

    /// <summary>Authentication used by the customer on your website Possible values are guest = no login occurred, customer is logged in as guest merchant-credentials = the customer logged in using credentials that are specific to you federated-id = the customer logged in using a federated ID issuer-credentials = the customer logged in using credentials from the card issuer (of the card used in this transaction) third-party-authentication = the customer logged in using third-party authentication fido-authentication = the customer logged in using a FIDO authenticator cico-b-connect-token = the customer logged in using Check-in/Check-out b.connect</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>Timestamp (YYYYMMDDHHmm) of the authentication of the customer to their account with you</summary>
    [JsonProperty("utcTimestamp")]
    public string? UtcTimestamp { get; set; }
}
