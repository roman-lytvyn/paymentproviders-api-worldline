using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SepaDirectDebitPaymentMethodSpecificOutput
{
    /// <summary>Object containing the results of the fraud screening</summary>
    [JsonProperty("fraudResults")]
    public FraudResults? FraudResults { get; set; }

    /// <summary>Output that is SEPA Direct Debit specific (i.e. the used mandate)</summary>
    [JsonProperty("paymentProduct771SpecificOutput")]
    public PaymentProduct771SpecificOutput? PaymentProduct771SpecificOutput { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }
}
