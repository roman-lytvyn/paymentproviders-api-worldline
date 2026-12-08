using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CompanyInformation
{
    /// <summary>Name of company, as a customer. For Klarna payment method, company name should be provided to trigger a B2B session. If nothing is provided, a B2C session will be the default.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
