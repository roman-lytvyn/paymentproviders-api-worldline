using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct3302SpecificInput
{
    /// <summary>This parameter defines the legal form of a business and is mandatory in B2B transactions, Accurate classification ensures compliance and optimized payment handling.</summary>
    [JsonProperty("organizationEntityType")]
    public string? OrganizationEntityType { get; set; }

    /// <summary>Unique identifier given by relevant authority verifying a business's legal registration. Mandatory in B2B transactions</summary>
    [JsonProperty("organizationRegistrationId")]
    public string? OrganizationRegistrationId { get; set; }

    /// <summary>Tax identification number used to validate a business's VAT compliance. Mandatory in B2B transactions</summary>
    [JsonProperty("vatId")]
    public string? VatId { get; set; }
}
