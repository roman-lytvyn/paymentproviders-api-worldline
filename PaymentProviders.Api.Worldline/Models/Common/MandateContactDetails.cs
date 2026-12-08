using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateContactDetails
{
    /// <summary>Email address of the customer</summary>
    [JsonProperty("emailAddress")]
    public string? EmailAddress { get; set; }

    /// <summary>International version of the phone number of the customer including the leading + (i.e. +4917612345678)</summary>
    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }
}
