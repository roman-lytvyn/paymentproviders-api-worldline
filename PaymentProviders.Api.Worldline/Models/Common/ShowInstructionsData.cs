using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ShowInstructionsData
{
    /// <summary>The data that should be shown to the customer that can be used to render the instructions in your own application or website.</summary>
    [JsonProperty("showData")]
    public string? ShowData { get; set; }
}
