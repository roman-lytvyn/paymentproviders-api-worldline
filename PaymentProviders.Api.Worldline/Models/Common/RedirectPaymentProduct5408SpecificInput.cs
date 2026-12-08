using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct5408SpecificInput
{
    /// <summary>Data of customer bank account</summary>
    [JsonProperty("customerBankAccount")]
    public CustomerBankAccount? CustomerBankAccount { get; set; }

    /// <summary>true - consumer can only use instant payment for Account to Account Bank transfer payments false - consumer can only use standard payment for Account to Account Bank transfer payments</summary>
    [JsonProperty("instantPaymentOnly")]
    public bool? InstantPaymentOnly { get; set; }
}
