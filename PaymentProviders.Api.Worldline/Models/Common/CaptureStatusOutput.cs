using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CaptureStatusOutput
{
    /// <summary>Numeric status code of the legacy API. The value can also be found in the BackOffice and in report files.</summary>
    [JsonProperty("statusCode")]
    public long? StatusCode { get; set; }
}
