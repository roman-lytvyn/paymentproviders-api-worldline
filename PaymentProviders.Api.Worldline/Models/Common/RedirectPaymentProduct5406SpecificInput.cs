using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct5406SpecificInput
{
    /// <summary>Data of customer bank account</summary>
    [JsonProperty("customerBankAccount")]
    public CustomerBankAccount? CustomerBankAccount { get; set; }
}
