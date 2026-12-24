using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandatePersonalNameResponse
{
    /// <summary>Given name(s) or first name(s) of the customer.</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>Surname(s) or last name(s) of the customer.</summary>
    [JsonProperty("surname")]
    public string? Surname { get; set; }
}
