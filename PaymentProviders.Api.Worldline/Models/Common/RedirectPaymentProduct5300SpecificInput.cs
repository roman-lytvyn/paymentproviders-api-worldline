using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct5300SpecificInput
{
    /// <summary>The city of the address where the customer was born</summary>
    [JsonProperty("birthCity")]
    public string? BirthCity { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code of the address where the customer was born</summary>
    [JsonProperty("birthCountry")]
    public string? BirthCountry { get; set; }

    /// <summary>The zip code of the address where the customer was born</summary>
    [JsonProperty("birthZipCode")]
    public string? BirthZipCode { get; set; }

    /// <summary>The channel used by the customer</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The number of customer's loyalty card or program</summary>
    [JsonProperty("loyaltyCardNumber")]
    public string? LoyaltyCardNumber { get; set; }

    /// <summary>The date of the second installment (YYYYMMDD)</summary>
    [JsonProperty("secondInstallmentPaymentDate")]
    public string? SecondInstallmentPaymentDate { get; set; }

    /// <summary>The duration of the session in seconds</summary>
    [JsonProperty("sessionDuration")]
    public long? SessionDuration { get; set; }

    /// <summary>Descriptive text that is used towards the customer, either during an online checkout at a third party or on the customer's statement.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The date and time after which the transaction will expire in UTC (format YYYY-MM-DDTHH:mm:ssZ)</summary>
    [JsonProperty("transactionExpirationDateTime")]
    public string? TransactionExpirationDateTime { get; set; }
}
