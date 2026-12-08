using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateCustomer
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

    /// <summary>Object containing consumer address details. Required for Create mandate and Create payment calls. Required for Create hostedCheckout calls where the IBAN is also provided.</summary>
    [JsonProperty("mandateAddress")]
    public MandateAddress? MandateAddress { get; set; }

    /// <summary>Object containing personal information of the customer. Required for Create mandate and Create payment calls.</summary>
    [JsonProperty("personalInformation")]
    public MandatePersonalInformation? PersonalInformation { get; set; }
}
