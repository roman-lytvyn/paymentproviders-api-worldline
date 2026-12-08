using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CursorPaginationInfo
{
    /// <summary>Indicates whether more results are available</summary>
    [JsonProperty("hasMore")]
    public bool? HasMore { get; set; }

    /// <summary>Opaque cursor for retrieving the next page. Null if no more results available.</summary>
    [JsonProperty("nextCursor")]
    public string? NextCursor { get; set; }
}
