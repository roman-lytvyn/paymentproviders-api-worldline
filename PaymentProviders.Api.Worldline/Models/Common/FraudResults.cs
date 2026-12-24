using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class FraudResults
{
    /// <summary>Resulting advice of the fraud prevention checks. Possible values are: accepted - Based on the checks performed the transaction can be accepted challenged - Based on the checks performed the transaction should be manually reviewed denied - Based on the checks performed the transaction should be rejected no-advice - No fraud check was requested/performed error - The fraud check resulted an error. Note that the fraud check was thus not performed.</summary>
    [JsonProperty("fraudServiceResult")]
    public string? FraudServiceResult { get; set; }
}
