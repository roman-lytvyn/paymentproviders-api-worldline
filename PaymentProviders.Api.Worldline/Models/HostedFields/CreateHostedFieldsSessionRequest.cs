using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreateHostedFieldsSessionRequest
{
    /// <summary>Locale used in the GUI towards the consumer.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>merchant site's origin.</summary>
    [JsonProperty("origin")]
    public string? Origin { get; set; }

    /// <summary>Optional object that limits which payment products are allowed in the session.</summary>
    [JsonProperty("paymentProductFilters")]
    public PaymentProductFiltersHostedFields? PaymentProductFilters { get; set; }

    /// <summary>These are your stored tokens that you can reuse during the session.</summary>
    [JsonProperty("tokens")]
    public List<string>? Tokens { get; set; }
}
