using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetPaymentProductGroupsResponse
{
    /// <summary>Array containing payment product groups and their characteristics</summary>
    [JsonProperty("paymentProductGroups")]
    public List<PaymentProductGroup>? PaymentProductGroups { get; set; }
}
