namespace PaymentProviders.Api.Worldline.Models;

/// <summary>How a card payment is authorized.</summary>
public static class AuthorizationMode
{
    public const string FinalAuthorization = "FINAL_AUTHORIZATION";

    public const string PreAuthorization = "PRE_AUTHORIZATION";

    public const string Sale = "SALE";
}
