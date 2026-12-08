using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SepaDirectDebitPaymentMethodSpecificInputBase
{
    /// <summary>Object containing information specific to SEPA Direct Debit</summary>
    [JsonProperty("paymentProduct771SpecificInput")]
    public SepaDirectDebitPaymentProduct771SpecificInputBase? PaymentProduct771SpecificInput { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }
}
