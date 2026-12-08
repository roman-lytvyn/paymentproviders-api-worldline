using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct5410SpecificInput
{
    [JsonProperty("secondInstallmentPaymentDate")]
    public string? SecondInstallmentPaymentDate { get; set; }
}
