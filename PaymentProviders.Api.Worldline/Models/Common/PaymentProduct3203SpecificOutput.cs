using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct3203SpecificOutput
{
    /// <summary>Object containing address information</summary>
    [JsonProperty("billingAddress")]
    public AddressPersonal? BillingAddress { get; set; }

    /// <summary>Object containing address information</summary>
    [JsonProperty("shippingAddress")]
    public AddressPersonal? ShippingAddress { get; set; }
}
