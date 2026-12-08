using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class LoanRecipient
{
    /// <summary>Should be filled with the last 10 digits of the bank account number of the recipient of the loan.</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>The date of birth of the customer of the recipient of the loan. Format YYYYMMDD</summary>
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Should be filled with the first 6 and last 4 digits of the PAN number of the recipient of the loan.</summary>
    [JsonProperty("partialPan")]
    public string? PartialPan { get; set; }

    /// <summary>Surname of the recipient of the loan.</summary>
    [JsonProperty("surname")]
    public string? Surname { get; set; }

    /// <summary>Zip code of the recipient of the loan</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }
}
