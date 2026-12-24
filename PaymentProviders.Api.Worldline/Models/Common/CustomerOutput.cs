using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CustomerOutput
{
    /// <summary>Object containing information on the device and browser of the customer</summary>
    [JsonProperty("device")]
    public CustomerDeviceOutput? Device { get; set; }
}
