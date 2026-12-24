namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Status of a payment link in its lifecycle.</summary>
public static class PaymentLinkStatus
{
    public const string Active = "ACTIVE";

    public const string Paid = "PAID";

    public const string Cancelled = "CANCELLED";

    public const string Expired = "EXPIRED";
}
