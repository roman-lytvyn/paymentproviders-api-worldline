using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AdditionalOrderInput
{
    /// <summary>Object that holds airline specific data</summary>
    [JsonProperty("airlineData")]
    public AirlineData? AirlineData { get; set; }

    /// <summary>Object containing specific data regarding the recipient of a loan in the UK</summary>
    [JsonProperty("loanRecipient")]
    public LoanRecipient? LoanRecipient { get; set; }

    /// <summary>Object that holds lodging specific data</summary>
    [JsonProperty("lodgingData")]
    public LodgingData? LodgingData { get; set; }

    /// <summary>Object that holds the purchase and usage type indicators</summary>
    [JsonProperty("typeInformation")]
    public OrderTypeInformation? TypeInformation { get; set; }
}
