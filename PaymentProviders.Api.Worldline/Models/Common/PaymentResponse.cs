using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentResponse
{
    /// <summary>Hosted Checkout specific information. Populated if the payment was created on the platform through a Hosted Checkout.</summary>
    [JsonProperty("hostedCheckoutSpecificOutput")]
    public HostedCheckoutSpecificOutput? HostedCheckoutSpecificOutput { get; set; }

    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Object containing operation details</summary>
    [JsonProperty("operationOutput")]
    public OperationOutput? OperationOutput { get; set; }

    /// <summary>Object containing payment details</summary>
    [JsonProperty("paymentOutput")]
    public PaymentOutput? PaymentOutput { get; set; }

    /// <summary>Session context information. This denotes the origin of the payment session, where the session originated from and that session's unique identifier</summary>
    [JsonProperty("sessionDetails")]
    public SessionDetails? SessionDetails { get; set; }

    /// <summary>Current high-level status of the payment in a human-readable form.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This object has the numeric representation of the current payment status, the timestamp of the last status change, and the performable action on the current payment resource. In case of failed payments and negative scenarios, detailed error information is listed.</summary>
    [JsonProperty("statusOutput")]
    public PaymentStatusOutput? StatusOutput { get; set; }
}
