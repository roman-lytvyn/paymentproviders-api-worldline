using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PersonalInformationToken
{
    [JsonProperty("name")]
    public PersonalNameToken? Name { get; set; }
}
