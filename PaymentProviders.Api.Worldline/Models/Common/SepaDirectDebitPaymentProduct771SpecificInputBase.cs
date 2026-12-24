using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SepaDirectDebitPaymentProduct771SpecificInputBase
{
    /// <summary>The unique reference of the existing mandate to use in this payment.</summary>
    [JsonProperty("existingUniqueMandateReference")]
    public string? ExistingUniqueMandateReference { get; set; }

    /// <summary>Object containing information to create a SEPA Direct Debit mandate.</summary>
    [JsonProperty("mandate")]
    public CreateMandateRequest? Mandate { get; set; }
}
