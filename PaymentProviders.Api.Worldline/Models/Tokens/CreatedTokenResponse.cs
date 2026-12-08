using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreatedTokenResponse
{
    [JsonProperty("card")]
    public CardWithoutCvv? Card { get; set; }

    /// <summary>The CRM (Customer Relationship Management) token group. CRM tokens are available to enhance knowledge of a merchant's customers by attempting to identify the customer.</summary>
    [JsonProperty("crmToken")]
    public CrmToken? CrmToken { get; set; }

    [JsonProperty("externalTokenLinked")]
    public ExternalTokenLinked? ExternalTokenLinked { get; set; }

    /// <summary>Indicates if a new token was created true - A new token was created false - A token with the same card number already exists and is returned. Please note that the existing token has not been updated. When you want to update other data then the card number, you need to update data stored in the token explicitly, as data is never updated during the creation of a token.</summary>
    [JsonProperty("isNewToken")]
    public bool? IsNewToken { get; set; }

    /// <summary>ID of the token</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>This is the status of the token in the hosted tokenization session. Possible values are: UNCHANGED - The token has not changed CREATED - The token has been created UPDATED - The token has been updated</summary>
    [JsonProperty("tokenStatus")]
    public string? TokenStatus { get; set; }
}
