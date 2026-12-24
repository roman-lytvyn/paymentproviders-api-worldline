using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreateMandateResponse
{
    /// <summary>Object containing the created mandate.</summary>
    [JsonProperty("mandate")]
    public MandateResponse? Mandate { get; set; }

    /// <summary>Object that contains the action, including the needed data, that you should perform next, showing the redirect to a third party to complete the payment or like showing instructions.</summary>
    [JsonProperty("merchantAction")]
    public MandateMerchantAction? MerchantAction { get; set; }
}
