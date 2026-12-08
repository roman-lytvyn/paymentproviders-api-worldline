using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct3204SpecificOutput
{
    /// <summary>The name given by the bank (the publisher of the mobile application) to identify the mobile account where the User will confirm the payment</summary>
    [JsonProperty("bankingAppLabel")]
    public string? BankingAppLabel { get; set; }
}
