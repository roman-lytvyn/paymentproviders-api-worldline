using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class DccCardSource
{
    [JsonProperty("card")]
    public CardInfo? Card { get; set; }

    /// <summary>Data that was encrypted client side containing all customer entered data elements like card data. Note: Because this data can only be submitted once to our system and contains encrypted card data you should not store it. As the data was captured within the context of a client session you also need to submit it to us before the session has expired.</summary>
    [JsonProperty("encryptedCustomerInput")]
    public string? EncryptedCustomerInput { get; set; }

    /// <summary>An Id of a hosted tokenization session</summary>
    [JsonProperty("hostedTokenizationId")]
    public string? HostedTokenizationId { get; set; }

    /// <summary>An identifier that represents card details that have previously been stored</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
