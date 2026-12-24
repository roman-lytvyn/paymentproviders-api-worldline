using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct5301SpecificInput
{
    /// <summary>invoice - The transaction is an invoice payment, transaction amount should be greater than €10 and less than €1500. * direct_debit - The transaction is a direct debit payment, transaction amount should be greater than €10 and less than €1500.</summary>
    [JsonProperty("paymentMethodType")]
    public string? PaymentMethodType { get; set; }
}
