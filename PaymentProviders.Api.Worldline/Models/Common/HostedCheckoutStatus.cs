namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Status of a hosted checkout.</summary>
public static class HostedCheckoutStatus
{
    public const string InProgress = "IN_PROGRESS";

    public const string PaymentCreated = "PAYMENT_CREATED";

    public const string CancelledByConsumer = "CANCELLED_BY_CONSUMER";
}
