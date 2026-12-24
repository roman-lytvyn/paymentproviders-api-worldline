using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundCardMethodSpecificOutput
{
    /// <summary>This object contains the acceptance information for the card payment authorization.</summary>
    [JsonProperty("acceptance")]
    public Acceptance? Acceptance { get; set; }

    /// <summary>Card Authorization code as returned by the acquirer</summary>
    [JsonProperty("authorisationCode")]
    public string? AuthorisationCode { get; set; }

    [JsonProperty("currencyConversion")]
    public CurrencyConversion? CurrencyConversion { get; set; }

    /// <summary>Instructions for reattempting a declined authorization. Provided only in case of declined authorization, for those acquirers that may respond with explicit instructions regarding potential reattempt processing.</summary>
    [JsonProperty("reattemptInstructions")]
    public ReattemptInstructions? ReattemptInstructions { get; set; }

    [JsonProperty("totalAmountPaid")]
    public long? TotalAmountPaid { get; set; }

    [JsonProperty("totalAmountRefunded")]
    public long? TotalAmountRefunded { get; set; }
}
