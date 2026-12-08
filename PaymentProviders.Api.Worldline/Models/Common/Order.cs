using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Order
{
    /// <summary>This object contains additional input on the order.</summary>
    [JsonProperty("additionalInput")]
    public AdditionalOrderInput? AdditionalInput { get; set; }

    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>Object containing the details of the customer</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    /// <summary>Object to apply a discount to the total basket by adding a discount line.</summary>
    [JsonProperty("discount")]
    public Discount? Discount { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction</summary>
    [JsonProperty("references")]
    public OrderReferences? References { get; set; }

    /// <summary>Object containing information regarding shipping / delivery</summary>
    [JsonProperty("shipping")]
    public Shipping? Shipping { get; set; }

    /// <summary>Shopping cart data, including items and specific amounts.</summary>
    [JsonProperty("shoppingCart")]
    public ShoppingCart? ShoppingCart { get; set; }

    /// <summary>Object containing specific input required to apply surcharging to an order.</summary>
    [JsonProperty("surchargeSpecificInput")]
    public SurchargeSpecificInput? SurchargeSpecificInput { get; set; }

    /// <summary>tax percentage, in hundredths of a percent. For example, for a tax percentage of 21%, this field should be set to 2100. Omit if not applicable or not known.</summary>
    [JsonProperty("taxPercentage")]
    public decimal? TaxPercentage { get; set; }

    /// <summary>Tax amount, in minor currency units of the order. Omit if not applicable or not known. This amount is assumed to be included in the order.AmountOfMoney for the payment. There is no validation on this field, outside the fact the amount should be lower than the total payment amount.</summary>
    [JsonProperty("totalTaxAmount")]
    public long? TotalTaxAmount { get; set; }
}
