namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Type of an amount of a breakdown.</summary>
public static class AmountBreakdownType
{
    public const string AirportTax = "AIRPORT_TAX";

    public const string ConsumptionTax = "CONSUMPTION_TAX";

    public const string Discount = "DISCOUNT";

    public const string Duty = "DUTY";

    public const string Shipping = "SHIPPING";

    public const string Vat = "VAT";

    public const string BaseAmount = "BASE_AMOUNT";
}
