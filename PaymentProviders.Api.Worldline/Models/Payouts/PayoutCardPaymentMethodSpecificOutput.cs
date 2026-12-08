using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PayoutCardPaymentMethodSpecificOutput
{
    /// <summary>This object contains the acceptance information for the card payment authorization.</summary>
    [JsonProperty("acceptance")]
    public Acceptance? Acceptance { get; set; }

    /// <summary>Card Authorization code as returned by the acquirer</summary>
    [JsonProperty("authorisationCode")]
    public string? AuthorisationCode { get; set; }

    /// <summary>Object containing card details</summary>
    [JsonProperty("card")]
    public CardEssentials? Card { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }
}
