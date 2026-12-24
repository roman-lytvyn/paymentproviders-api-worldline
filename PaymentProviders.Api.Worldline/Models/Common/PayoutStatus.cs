namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Status of a payout, as sent in the <c>status</c> member of a payout.</summary>
public static class PayoutStatus
{
    public const string Created = "CREATED";

    public const string PendingApproval = "PENDING_APPROVAL";

    public const string Rejected = "REJECTED";

    public const string PayoutRequested = "PAYOUT_REQUESTED";

    public const string AccountCredited = "ACCOUNT_CREDITED";

    public const string RejectedCredit = "REJECTED_CREDIT";

    public const string Cancelled = "CANCELLED";

    public const string Reversed = "REVERSED";
}
