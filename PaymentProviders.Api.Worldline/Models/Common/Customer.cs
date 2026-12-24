using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Customer
{
    /// <summary>Object containing data related to the account the customer has with you</summary>
    [JsonProperty("account")]
    public CustomerAccount? Account { get; set; }

    /// <summary>Type of the customer account that is used to place this order. Can have one of the following values: none - The account that was used to place the order with is a guest account or no account was used at all created - The customer account was created during this transaction existing - The customer account was an already existing account prior to this transaction</summary>
    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    /// <summary>Object containing billing address details.</summary>
    [JsonProperty("billingAddress")]
    public Address? BillingAddress { get; set; }

    /// <summary>Object containing company information</summary>
    [JsonProperty("companyInformation")]
    public CompanyInformation? CompanyInformation { get; set; }

    /// <summary>Object containing contact details like email address and phone number</summary>
    [JsonProperty("contactDetails")]
    public ContactDetails? ContactDetails { get; set; }

    /// <summary>Object containing information on the device and browser of the customer</summary>
    [JsonProperty("device")]
    public CustomerDevice? Device { get; set; }

    /// <summary>Fiscal registration number of the customer or the tax registration number of the company for a business customer. Please find below specifics per country: Brazil - Consumer (CPF) with a length of 11 digits Brazil - Company (CNPJ) with a length of 14 digits Denmark - Consumer (CPR-nummer or personnummer) with a length of 10 digits Finland - Consumer (Finnish: henkilötunnus (abbreviated as HETU), Swedish: personbeteckning) with a length of 11 characters Norway - Consumer (fødselsnummer) with a length of 11 digits Sweden - Consumer (personnummer) with a length of 10 or 12 digits</summary>
    [JsonProperty("fiscalNumber")]
    public string? FiscalNumber { get; set; }

    /// <summary>The locale that the customer should be addressed in (for 3rd parties). Note that some third party providers only support the languageCode part of the locale, in those cases we will only use part of the locale provided.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>Your identifier for the customer. It is used in the fraud-screening process for payments on the payment platform.</summary>
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    /// <summary>Object containing personal information like name, date of birth and gender.</summary>
    [JsonProperty("personalInformation")]
    public PersonalInformation? PersonalInformation { get; set; }
}
