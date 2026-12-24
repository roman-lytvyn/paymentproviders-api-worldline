using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SubsequentPaymentRequest
{
    /// <summary>This object contains additional subsequent details for omnichannel merchants.</summary>
    [JsonProperty("omnichannelSubsequentSpecificInput")]
    public OmnichannelSubsequentSpecificInput? OmnichannelSubsequentSpecificInput { get; set; }

    /// <summary>The order object contains order-related data; Please note that this object is required to submit the amount.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Specific data is required for Bizum subsequent payment.</summary>
    [JsonProperty("subsequentPaymentProduct5001SpecificInput")]
    public SubsequentPaymentProduct5001SpecificInput? SubsequentPaymentProduct5001SpecificInput { get; set; }

    /// <summary>Object containing the specific input details for subsequent card payments</summary>
    [JsonProperty("subsequentcardPaymentMethodSpecificInput")]
    public SubsequentCardPaymentMethodSpecificInput? SubsequentcardPaymentMethodSpecificInput { get; set; }
}
