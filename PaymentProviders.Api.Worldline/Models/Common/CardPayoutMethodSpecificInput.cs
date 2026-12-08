using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CardPayoutMethodSpecificInput
{
    /// <summary>Object containing card details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>A unique identifier that references a previously created hosted fields session. Use this field to reuse the payment method details securely captured in the referenced hosted fields session.</summary>
    [JsonProperty("hostedFieldsSessionId")]
    public string? HostedFieldsSessionId { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>Allows you to additionally specify the reason for initiating the payout for authorization purposes. If this field is not specified, authorization of the payment will be made according to your merchant profile. Possible values are: Gambling Refund Loyalty</summary>
    [JsonProperty("payoutReason")]
    public string? PayoutReason { get; set; }

    /// <summary>ID of the token</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
