using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct3012
{
    /// <summary>Contains a value which can be used to build a QR code (intended to be scanned by a device with the Bancontact app)</summary>
    [JsonProperty("qrCode")]
    public string? QrCode { get; set; }

    /// <summary>Contains URL intent that can be used as the link of an &amp;quot;open the app&amp;quot; button on a device</summary>
    [JsonProperty("urlIntent")]
    public string? UrlIntent { get; set; }
}
