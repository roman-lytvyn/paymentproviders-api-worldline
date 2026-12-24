using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CardInstallmentDetails
{
    /// <summary>first = This transaction is the first of a series of installment transactions subsequent = This transaction is a subsequent transaction in a series of installment transactions Note: For any first of an installment the system will automatically create a token as you will need to use a token for any subsequent installment transactions. In case a token already exists this is indicated in the response with a value of False for the isNewToken property in the response.</summary>
    [JsonProperty("installmentPaymentSequenceIndicator")]
    public string? InstallmentPaymentSequenceIndicator { get; set; }
}
