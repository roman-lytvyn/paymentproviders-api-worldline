using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RateDetails
{
    /// <summary>Expressed as a percentage, applied to convert the original amount into the resulting amount without charge</summary>
    [JsonProperty("exchangeRate")]
    public decimal? ExchangeRate { get; set; }

    /// <summary>Exchange rate, expressed as a percentage, applied to convert the resulting amount into the original amount</summary>
    [JsonProperty("invertedExchangeRate")]
    public decimal? InvertedExchangeRate { get; set; }

    /// <summary>The markup is the percentage added to the exchange rate by a provider when they sell you currency.</summary>
    [JsonProperty("markUpRate")]
    public decimal? MarkUpRate { get; set; }

    /// <summary>Date and time at which the exchange rate has been quoted</summary>
    [JsonProperty("quotationDateTime")]
    public string? QuotationDateTime { get; set; }

    /// <summary>Indicates the exchange rate source name. The rate source is supplied for receipt printing purposes and to meet regulatory requirements where applicable</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }
}
