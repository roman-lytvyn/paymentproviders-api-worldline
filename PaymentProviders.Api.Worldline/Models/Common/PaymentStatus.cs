namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Status of a payment, as sent in the <c>status</c> member of a payment.</summary>
public static class PaymentStatus
{
    public const string Created = "CREATED";

    public const string Cancelled = "CANCELLED";

    public const string Rejected = "REJECTED";

    public const string RejectedCapture = "REJECTED_CAPTURE";

    public const string Redirected = "REDIRECTED";

    public const string PendingPayment = "PENDING_PAYMENT";

    public const string PendingCompletion = "PENDING_COMPLETION";

    public const string PendingCapture = "PENDING_CAPTURE";

    public const string AuthorizationRequested = "AUTHORIZATION_REQUESTED";

    public const string CaptureRequested = "CAPTURE_REQUESTED";

    public const string Captured = "CAPTURED";

    public const string Paid = "PAID";

    public const string AccountVerified = "ACCOUNT_VERIFIED";

    public const string Chargebacked = "CHARGEBACKED";

    public const string Reversed = "REVERSED";

    public const string RefundRequested = "REFUND_REQUESTED";

    public const string Refunded = "REFUNDED";
}
