using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandatePersonalName
{
    /// <summary>Given name(s) or first name(s) of the customer. Required for Create mandate and Create payment calls.</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>Surname(s) or last name(s) of the customer. Required for Create mandate and Create payment calls.</summary>
    [JsonProperty("surname")]
    public string? Surname { get; set; }
}
