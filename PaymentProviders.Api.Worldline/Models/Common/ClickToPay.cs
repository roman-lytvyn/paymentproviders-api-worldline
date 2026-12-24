using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ClickToPay
{
    [JsonProperty("isClickToPayPayment")]
    public bool? IsClickToPayPayment { get; set; }
}
