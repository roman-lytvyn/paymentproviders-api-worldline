using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CurrencyConversionResult
{
    /// <summary>Functional response to the request: Allowed: Dynamic currency conversion may be offered to the cardholder InvalidCard: The card is not valid for dynamic currency conversion InvalidMerchant: The card acceptor has not been recognised NoRate: Exchange rates are not available NotAvailable: Dynamic currency conversion is not available for other reason</summary>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <summary>Plain text explaining the result of the currency conversion request</summary>
    [JsonProperty("resultReason")]
    public string? ResultReason { get; set; }
}
