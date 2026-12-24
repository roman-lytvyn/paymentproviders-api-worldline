using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5001SpecificOutput
{
    /// <summary>The account number is associated with the funding.</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>The reference returned by redsys to identify the transaction</summary>
    [JsonProperty("authorisationCode")]
    public string? AuthorisationCode { get; set; }

    /// <summary>Determines the Fraud liability. Possible values are: issuer - Fraud liability shifts to the issuer (eq. exemption accepted) merchant - Fraud liability with the merchant Note: When not filled in, Fraud liability is not applicable for the current transaction.</summary>
    [JsonProperty("liability")]
    public string? Liability { get; set; }

    /// <summary>The mobile phone number used for this transaction</summary>
    [JsonProperty("mobilePhoneNumber")]
    public string? MobilePhoneNumber { get; set; }

    /// <summary>The reference returned by redsys to identify the operation</summary>
    [JsonProperty("operationCode")]
    public string? OperationCode { get; set; }
}
