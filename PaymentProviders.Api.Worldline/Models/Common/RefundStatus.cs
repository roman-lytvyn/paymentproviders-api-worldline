namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Status of a refund, as sent in the <c>status</c> member of a refund.</summary>
public static class RefundStatus
{
    public const string Created = "CREATED";

    public const string PendingApproval = "PENDING_APPROVAL";

    public const string Rejected = "REJECTED";

    public const string RefundRequested = "REFUND_REQUESTED";

    public const string Captured = "CAPTURED";

    public const string Refunded = "REFUNDED";

    public const string Cancelled = "CANCELLED";
}
