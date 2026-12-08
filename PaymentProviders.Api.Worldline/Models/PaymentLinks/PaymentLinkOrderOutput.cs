using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentLinkOrderOutput
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amount")]
    public AmountOfMoney? Amount { get; set; }

    /// <summary>Your unique reference of the transaction that is also returned in our report files. This is almost always used for your reconciliation of our report files. It is highly recommended to provide a single MerchantReference per unique order on your side</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>Object containing details how surcharge will be applied to a payment link.</summary>
    [JsonProperty("surchargeSpecificOutput")]
    public SurchargeForPaymentLink? SurchargeSpecificOutput { get; set; }
}
