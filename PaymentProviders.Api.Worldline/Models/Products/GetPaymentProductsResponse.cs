using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetPaymentProductsResponse
{
    /// <summary>Array containing payment products and their characteristics</summary>
    [JsonProperty("paymentProducts")]
    public List<PaymentProduct>? PaymentProducts { get; set; }
}
