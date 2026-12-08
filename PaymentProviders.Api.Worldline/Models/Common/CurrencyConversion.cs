using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CurrencyConversion
{
    /// <summary>Dynamic Currency Conversion(DCC) Proposal accepted by user</summary>
    [JsonProperty("acceptedByUser")]
    public bool? AcceptedByUser { get; set; }

    /// <summary>Details of currency conversion to be proposed to the cardholder</summary>
    [JsonProperty("proposal")]
    public DccProposal? Proposal { get; set; }
}
