using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetHostedCheckoutResponse
{
    /// <summary>This object will return the details of the payment after the payment is cancelled by the customer or by expiration, rejected or authorized</summary>
    [JsonProperty("createdPaymentOutput")]
    public CreatedPaymentOutput? CreatedPaymentOutput { get; set; }

    /// <summary>This is the status of the hosted checkout. Possible values are: IN_PROGRESS - The checkout is still in progress and has not finished yet PAYMENT_CREATED - A payment has been created CANCELLED_BY_CONSUMER - The HostedCheckout session have been cancelled by the customer or by expiration</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
