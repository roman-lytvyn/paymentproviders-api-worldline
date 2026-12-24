using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateCustomerResponse
{
    /// <summary>Object containing IBAN information</summary>
    [JsonProperty("bankAccountIban")]
    public BankAccountIban? BankAccountIban { get; set; }

    /// <summary>Name of company, as a customer</summary>
    [JsonProperty("companyName")]
    public string? CompanyName { get; set; }

    /// <summary>Object containing email address</summary>
    [JsonProperty("contactDetails")]
    public MandateContactDetails? ContactDetails { get; set; }

    /// <summary>Object containing consumer address details</summary>
    [JsonProperty("mandateAddress")]
    public MandateAddressResponse? MandateAddress { get; set; }

    /// <summary>Object containing personal information of the customer</summary>
    [JsonProperty("personalInformation")]
    public MandatePersonalInformationResponse? PersonalInformation { get; set; }
}
