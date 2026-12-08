using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ImportCofSeriesResponse
{
    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }
}
