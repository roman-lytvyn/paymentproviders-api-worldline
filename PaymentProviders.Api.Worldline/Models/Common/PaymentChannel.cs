namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Channel through which a card payment is created.</summary>
public static class PaymentChannel
{
    public const string Ecommerce = "ECOMMERCE";

    public const string Moto = "MOTO";

    public const string Mail = "MAIL";

    public const string Telephone = "TELEPHONE";
}
