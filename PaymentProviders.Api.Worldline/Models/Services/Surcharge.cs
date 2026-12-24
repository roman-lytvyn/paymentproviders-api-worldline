using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Surcharge
{
    /// <summary>The amount of money to be charged to a payer not including any surcharge amount.</summary>
    [JsonProperty("netAmount")]
    public AmountOfMoney? NetAmount { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>Token describing result. OK - A Surcharge Amount was successfully calculated, NO_SURCHARGE - A configured surcharge rate could not be found for the payment product</summary>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <summary>The amount of money to be charged to a payer, in addition to the net amount to cover the cost of processing that payment. This value is calculated on the payment amount provided in the request, and the applicable ad valorem and/or specific surcharge rate configured for the merchant, for that payment.</summary>
    [JsonProperty("surchargeAmount")]
    public AmountOfMoney? SurchargeAmount { get; set; }

    /// <summary>A summary of surcharge details used in the calculation of the surcharge amount. Null if result = NO_SURCHARGE</summary>
    [JsonProperty("surchargeRate")]
    public SurchargeRate? SurchargeRate { get; set; }

    /// <summary>The amount of money to be charged to a payer including any applicable surcharge. If you intend to apply additional services to the transaction before processing payment (such as DCC- Dynamic Currency Conversion), it is important to use this amount containing the surcharge instead of the net amount.</summary>
    [JsonProperty("totalAmount")]
    public AmountOfMoney? TotalAmount { get; set; }
}
