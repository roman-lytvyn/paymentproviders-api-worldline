using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CustomerToken
{
    /// <summary>Object containing billing address details.</summary>
    [JsonProperty("billingAddress")]
    public Address? BillingAddress { get; set; }

    /// <summary>Object containing company information</summary>
    [JsonProperty("companyInformation")]
    public CompanyInformation? CompanyInformation { get; set; }

    [JsonProperty("personalInformation")]
    public PersonalInformationToken? PersonalInformation { get; set; }
}
