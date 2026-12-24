using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct3116SpecificInput
{
    /// <summary>Determines how the remaining payment amount is handled if the initial payment is insufficient. true : The payment process will continue on our side, allowing the customer to pay the outstanding amount using a different payment method. false : Merchant must create and process a separate payment for the remaining amount independently.</summary>
    [JsonProperty("completeRemainingPaymentAmount")]
    public bool? CompleteRemainingPaymentAmount { get; set; }
}
