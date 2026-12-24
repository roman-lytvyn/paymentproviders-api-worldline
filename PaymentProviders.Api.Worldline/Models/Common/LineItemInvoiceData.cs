using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class LineItemInvoiceData
{
    /// <summary>Shopping cart item description</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
