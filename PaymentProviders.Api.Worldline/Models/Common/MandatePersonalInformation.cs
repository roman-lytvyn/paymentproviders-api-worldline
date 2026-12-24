using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandatePersonalInformation
{
    /// <summary>Object containing the name details of the customer. Required for Create mandate and Create payment calls.</summary>
    [JsonProperty("name")]
    public MandatePersonalName? Name { get; set; }

    /// <summary>Object containing the title of the customer (Mr, Miss or Mrs)</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }
}
