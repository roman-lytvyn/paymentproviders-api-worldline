using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ContactDetails
{
    /// <summary>Email address of the customer</summary>
    [JsonProperty("emailAddress")]
    public string? EmailAddress { get; set; }

    /// <summary>International version of the fax number of the customer including the leading + (i.e. +16127779311)</summary>
    [JsonProperty("faxNumber")]
    public string? FaxNumber { get; set; }

    /// <summary>International version of the mobile phone number of the customer including the leading + (i.e. +16127779311)</summary>
    [JsonProperty("mobilePhoneNumber")]
    public string? MobilePhoneNumber { get; set; }

    /// <summary>International version of the phone number of the customer including the leading + (i.e. +16127779311)</summary>
    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    /// <summary>International version of the work phone number of the customer including the leading + (i.e. +31235671500)</summary>
    [JsonProperty("workPhoneNumber")]
    public string? WorkPhoneNumber { get; set; }
}
