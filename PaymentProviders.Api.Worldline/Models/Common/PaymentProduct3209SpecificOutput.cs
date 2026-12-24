using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct3209SpecificOutput
{
    /// <summary>This field indicates the text that must be returned and shown to the buyer to be compliant with the law regulating this payment product.</summary>
    [JsonProperty("buyerCompliantBankMessage")]
    public string? BuyerCompliantBankMessage { get; set; }
}
