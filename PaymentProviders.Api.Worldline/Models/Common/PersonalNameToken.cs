using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PersonalNameToken
{
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("surname")]
    public string? Surname { get; set; }
}
