using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandatePersonalInformationResponse
{
    /// <summary>Object containing the name details of the customer.</summary>
    [JsonProperty("name")]
    public MandatePersonalNameResponse? Name { get; set; }

    /// <summary>Object containing the title of the customer (Mr, Miss or Mrs)</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }
}
