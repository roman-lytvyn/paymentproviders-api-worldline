using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CurrencyConversionResponse
{
    /// <summary>The identifier of the Dynamic Currency Conversion(DCC) session that has been created. 'dccSessionId' will be populated exclusively when the result is &amp;quot;Allowed&amp;quot; for other outcomes such as &amp;quot;InvalidCard&amp;quot;, &amp;quot;InvalidMerchant&amp;quot;, &amp;quot;NoRate&amp;quot; or &amp;quot;NotAvailable&amp;quot; this field value will be an empty string.</summary>
    [JsonProperty("dccSessionId")]
    public string? DccSessionId { get; set; }

    /// <summary>Details of currency conversion to be proposed to the cardholder</summary>
    [JsonProperty("proposal")]
    public DccProposal? Proposal { get; set; }

    /// <summary>Result of a requested currency conversion</summary>
    [JsonProperty("result")]
    public CurrencyConversionResult? Result { get; set; }
}
