namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Advice of the fraud prevention checks of a card payment.</summary>
public static class FraudAdvice
{
    public const string Accepted = "accepted";

    public const string Challenged = "challenged";

    public const string Denied = "denied";

    public const string NoAdvice = "no-advice";

    public const string Error = "error";
}
