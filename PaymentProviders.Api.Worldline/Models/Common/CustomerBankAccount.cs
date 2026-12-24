using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CustomerBankAccount
{
    /// <summary>Name of account holder</summary>
    [JsonProperty("accountHolderName")]
    public string? AccountHolderName { get; set; }

    /// <summary>Bank Identification Code</summary>
    [JsonProperty("bic")]
    public string? Bic { get; set; }

    /// <summary>The IBAN is the International Bank Account Number. It is an internationally agreed format for the BBAN and includes the ISO country code and two check digits.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
