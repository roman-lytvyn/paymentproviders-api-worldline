using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct5001SpecificInput
{
    /// <summary>In PSD2, the ExemptionRequest field is used by merchants requesting an exemption when not using authentication on a transaction, in order to keep the conversion up. This field indicates the reason for the authentication exemption request. Allowed values: low-value - The transaction amount is below the 30€, with a maximum of 5 transactions or €100 accumulated per customer. transaction-risk-analysis - The transaction has been assessed as low risk by the merchant's fraud prevention system.</summary>
    [JsonProperty("exemptionRequest")]
    public string? ExemptionRequest { get; set; }

    /// <summary>Determines the type of the subsequent that will be used. Allowed values: recurring - Transactions processed at fixed, regular intervals not to exceed one year between Transactions, representing an agreement between a consumer and a merchant to purchase goods or services provided over a period of time. Note that a recurring MIT transaction is initiated by the merchant (payee) not the customer (payer) and so is out of scope of PSD2. Recurring transactions that are in scope of PSD2 (and therefore may benefit from the recurring transaction exemption) are those that are customer (payer) initiates, e.g. standing orders set up from a bank account. installment - Installment payments describe a single purchase of goods or services billed to a consumer in multiple transactions over a period of time agreed by the consumer and merchant. other - other cases</summary>
    [JsonProperty("subsequentType")]
    public string? SubsequentType { get; set; }
}
