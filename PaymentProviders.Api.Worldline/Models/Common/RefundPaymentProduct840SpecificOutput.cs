using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundPaymentProduct840SpecificOutput
{
    [JsonProperty("customerAccount")]
    public RefundPaymentProduct840CustomerAccount? CustomerAccount { get; set; }
}
