using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct840CustomerAccount
{
    /// <summary>Username with which the PayPal account holder has registered at PayPal</summary>
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    /// <summary>Name of the company in case the PayPal account is owned by a business</summary>
    [JsonProperty("companyName")]
    public string? CompanyName { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>Status of the PayPal account verified - PayPal has verified the funding means for this account unverified - PayPal has not verified the funding means for this account</summary>
    [JsonProperty("customerAccountStatus")]
    public string? CustomerAccountStatus { get; set; }

    /// <summary>Status of the customer's shipping address as registered by PayPal none - Status is unknown at PayPal confirmed - The address has been confirmed unconfirmed - The address has not been confirmed</summary>
    [JsonProperty("customerAddressStatus")]
    public string? CustomerAddressStatus { get; set; }

    /// <summary>First name of the PayPal account holder</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>The unique identifier of a PayPal account and will never change in the life cycle of a PayPal account</summary>
    [JsonProperty("payerId")]
    public string? PayerId { get; set; }

    /// <summary>Surname of the PayPal account holder</summary>
    [JsonProperty("surname")]
    public string? Surname { get; set; }
}
