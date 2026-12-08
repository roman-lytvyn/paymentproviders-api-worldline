using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentAccountOnFile
{
    /// <summary>The date (YYYYMMDD) when the payment account on file was first created. In case a token is used for the transaction we will use the creation date of the token in our system in case you leave this property empty.</summary>
    [JsonProperty("createDate")]
    public string? CreateDate { get; set; }

    /// <summary>Number of attempts made to add new card to the customer account in the last 24 hours</summary>
    [JsonProperty("numberOfCardOnFileCreationAttemptsLast24Hours")]
    public long? NumberOfCardOnFileCreationAttemptsLast24Hours { get; set; }
}
