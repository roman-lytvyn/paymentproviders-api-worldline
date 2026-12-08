using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SubMerchant
{
    /// <summary>Object containing billing address details.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>Business Establishment Directory Identification System</summary>
    [JsonProperty("companyIdentificationNumber")]
    public string? CompanyIdentificationNumber { get; set; }

    /// <summary>Name of the sales establishment requesting the transaction.</summary>
    [JsonProperty("companyName")]
    public string? CompanyName { get; set; }

    /// <summary>MCC is a four-digit number that classifies the type of goods or services a business offers.</summary>
    [JsonProperty("merchantCategoryCode")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>Merchant Identifier is a value defined by the acquirer.</summary>
    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    /// <summary>Website address of the submerchant.</summary>
    [JsonProperty("website")]
    public string? Website { get; set; }
}
