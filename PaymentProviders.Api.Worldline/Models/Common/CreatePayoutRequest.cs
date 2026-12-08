using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreatePayoutRequest
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>Object containing the payout details for a card</summary>
    [JsonProperty("cardPayoutMethodSpecificInput")]
    public CardPayoutMethodSpecificInput? CardPayoutMethodSpecificInput { get; set; }

    /// <summary>Deprecated : It is recommended to use the new merchantReconciliationReference for the same usage, and the new softDescriptor on top only in case you start needing another specific value to be pushed to the cardholder statement.</summary>
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    /// <summary>This section will contain feedback Urls to provide feedback on the payment.</summary>
    [JsonProperty("feedbacks")]
    public Feedbacks? Feedbacks { get; set; }

    /// <summary>Object containing the additional payout details for an Omnichannel merchant</summary>
    [JsonProperty("omnichannelPayoutSpecificInput")]
    public OmnichannelPayoutSpecificInput? OmnichannelPayoutSpecificInput { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction. Deprecated for capture/refund : Use operationReferences instead.</summary>
    [JsonProperty("references")]
    public PaymentReferences? References { get; set; }
}
