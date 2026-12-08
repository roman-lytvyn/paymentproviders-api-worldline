using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ShowFormData
{
    /// <summary>Contains the third party data for payment product 11 (Offline Bank transfer)</summary>
    [JsonProperty("paymentProduct11")]
    public PaymentProduct11? PaymentProduct11 { get; set; }

    /// <summary>Contains the third party data for payment product 3012 (Bancontact)</summary>
    [JsonProperty("paymentProduct3012")]
    public PaymentProduct3012? PaymentProduct3012 { get; set; }

    /// <summary>Contains the third party data for payment product 350 (Swish)</summary>
    [JsonProperty("paymentProduct350")]
    public PaymentProduct350? PaymentProduct350 { get; set; }

    /// <summary>Deprecated by pendingAuthentication. Contains the third party data for payment product 5001 (Bizum)</summary>
    [JsonProperty("paymentProduct5001")]
    public PaymentProduct5001? PaymentProduct5001 { get; set; }

    /// <summary>Contains the third party data for payment product 5404 (WeChat Pay)</summary>
    [JsonProperty("paymentProduct5404")]
    public PaymentProduct5404? PaymentProduct5404 { get; set; }

    /// <summary>Contains the third party data for payment product 5407 (Twint)</summary>
    [JsonProperty("paymentProduct5407")]
    public PaymentProduct5407? PaymentProduct5407 { get; set; }

    /// <summary>Contains the third party data for payment product 5412 (Chèque-Vacances Connect)</summary>
    [JsonProperty("paymentProduct5412")]
    public PaymentProduct5412? PaymentProduct5412 { get; set; }

    /// <summary>Contains the third party data for payment product 840 (PayPal)</summary>
    [JsonProperty("paymentProduct840")]
    public PaymentProduct840? PaymentProduct840 { get; set; }

    /// <summary>Contains the third party data for payment product requiring an external authentication (e.g., Bizum, CV Connect)</summary>
    [JsonProperty("pendingAuthentication")]
    public PendingAuthentication? PendingAuthentication { get; set; }
}
