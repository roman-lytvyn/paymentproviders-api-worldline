using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class DccProposal
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("baseAmount")]
    public AmountOfMoney? BaseAmount { get; set; }

    /// <summary>Card scheme disclaimer to present to the cardholder</summary>
    [JsonProperty("disclaimerDisplay")]
    public string? DisclaimerDisplay { get; set; }

    /// <summary>Card scheme disclaimer to print within cardholder receipt</summary>
    [JsonProperty("disclaimerReceipt")]
    public string? DisclaimerReceipt { get; set; }

    /// <summary>Rate details given by the Dynamic Currency Conversion(DCC) provider</summary>
    [JsonProperty("rate")]
    public RateDetails? Rate { get; set; }

    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("targetAmount")]
    public AmountOfMoney? TargetAmount { get; set; }
}
