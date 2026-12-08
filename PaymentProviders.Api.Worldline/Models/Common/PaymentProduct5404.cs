using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5404
{
    /// <summary>Contains a application switch url that should open WeChat Pay application in mobile device (intended to be used by a device with the WeChat Pay app)</summary>
    [JsonProperty("appSwitchLink")]
    public string? AppSwitchLink { get; set; }

    /// <summary>Contains a QR code url that can be used to build a QR code (intended to be scanned by a device with the WeChat Pay app)</summary>
    [JsonProperty("qrCodeUrl")]
    public string? QrCodeUrl { get; set; }
}
