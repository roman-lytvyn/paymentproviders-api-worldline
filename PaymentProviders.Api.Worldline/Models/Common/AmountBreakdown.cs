using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AmountBreakdown
{
    /// <summary>Amount in cents and always having 2 decimals</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Type of the amount. Each type is only allowed to be provided once. Allowed values: AIRPORT_TAX - The amount of tax paid for the airport, with the last 2 digits implied as decimal places. CONSUMPTION_TAX - The amount of consumption tax paid by the customer, with the last 2 digits implied as decimal places. DISCOUNT - Discount on the entire transaction, with the last 2 digits implied as decimal places. DUTY - Duty on the entire transaction, with the last 2 digits implied as decimal places. SHIPPING - Shipping cost on the entire transaction, with the last 2 digits implied as decimal places. VAT - Total amount of VAT paid on the transaction, with the last 2 digits implied as decimal places. BASE_AMOUNT - Order amount excluding all taxes, discount &amp;amp; shipping costs, with the last 2 digits implied as decimal places. Note: BASE_AMOUNT is only supported by the payment platform.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
