using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CustomerPaymentActivity
{
    /// <summary>Number of payment attempts (so including unsuccessful ones) made by this customer with you in the last 24 hours</summary>
    [JsonProperty("numberOfPaymentAttemptsLast24Hours")]
    public long? NumberOfPaymentAttemptsLast24Hours { get; set; }

    /// <summary>Number of payment attempts (so including unsuccessful ones) made by this customer with you in the last 12 months</summary>
    [JsonProperty("numberOfPaymentAttemptsLastYear")]
    public long? NumberOfPaymentAttemptsLastYear { get; set; }

    /// <summary>Number of successful purchases made by this customer with you in the last 6 months</summary>
    [JsonProperty("numberOfPurchasesLast6Months")]
    public long? NumberOfPurchasesLast6Months { get; set; }
}
