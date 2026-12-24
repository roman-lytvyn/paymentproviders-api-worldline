namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Kinds of webhook events, as sent in the <c>type</c> member of a webhook.</summary>
public static class WebhookEvents
{
    public const string PaymentCreated = "payment.created";

    public const string PaymentRedirected = "payment.redirected";

    public const string PaymentPendingPayment = "payment.pending_payment";

    public const string PaymentPendingCompletion = "payment.pending_completion";

    public const string PaymentPendingCapture = "payment.pending_capture";

    public const string PaymentAuthorizationRequested = "payment.authorization_requested";

    public const string PaymentCaptureRequested = "payment.capture_requested";

    public const string PaymentCaptured = "payment.captured";

    public const string PaymentPaid = "payment.paid";

    public const string PaymentAccountVerified = "payment.account_verified";

    public const string PaymentReversed = "payment.reversed";

    public const string PaymentChargebacked = "payment.chargebacked";

    public const string PaymentRejected = "payment.rejected";

    public const string PaymentRejectedCapture = "payment.rejected_capture";

    public const string PaymentCancelled = "payment.cancelled";

    public const string RefundRefundRequested = "refund.refund_requested";

    public const string RefundCaptured = "refund.captured";

    public const string RefundRefunded = "refund.refunded";

    public const string RefundRejected = "refund.rejected";

    public const string RefundCancelled = "refund.cancelled";

    public const string PayoutCreated = "payout.created";

    public const string PayoutPendingApproval = "payout.pending_approval";

    public const string PayoutRejected = "payout.rejected";

    public const string PayoutPayoutRequested = "payout.payout_requested";

    public const string PayoutAccountCredited = "payout.account_credited";

    public const string PayoutRejectedCredit = "payout.rejected_credit";

    public const string PayoutCancelled = "payout.cancelled";

    public const string PayoutReversed = "payout.reversed";
}
