using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ApiParameters
{
    /// <summary>The following fields need to be provided to the amex field within the configuration.</summary>
    [JsonProperty("amex")]
    public Amex? Amex { get; set; }

    /// <summary>The following fields need to be provided to the cb field within the configuration.</summary>
    [JsonProperty("cb")]
    public PaymentProduct5002defaultBrandParameters? Cb { get; set; }

    /// <summary>The following fields need to be provided to the eftpos field within the configuration.</summary>
    [JsonProperty("eftpos")]
    public PaymentProduct5002defaultBrandParameters? Eftpos { get; set; }

    /// <summary>The following fields need to be provided to the mastercard field within the configuration.</summary>
    [JsonProperty("mastercard")]
    public Mastercard? Mastercard { get; set; }

    /// <summary>The following fields need to be provided to the visa field within the configuration.</summary>
    [JsonProperty("visa")]
    public Visa? Visa { get; set; }
}
