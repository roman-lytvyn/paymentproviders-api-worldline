using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class OrderLineDetails
{
    /// <summary>Amount in the smallest currency unit, i.e.: EUR is a 2-decimals currency, the value 1234 will result in EUR 12.34 KWD is a 3-decimals currency, the value 1234 will result in KWD 1.234 JPY is a zero-decimal currency, the value 1234 will result in JPY 1234</summary>
    [JsonProperty("discountAmount")]
    public long? DiscountAmount { get; set; }

    /// <summary>The brand of the product.</summary>
    [JsonProperty("productBrand")]
    public string? ProductBrand { get; set; }

    /// <summary>Product or UPC Code</summary>
    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    /// <summary>The name of the product.</summary>
    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    /// <summary>The price of one unit of the product, the value should be zero or greater</summary>
    [JsonProperty("productPrice")]
    public long? ProductPrice { get; set; }

    /// <summary>Code used to classify items that are purchased</summary>
    [JsonProperty("productType")]
    public string? ProductType { get; set; }

    /// <summary>Quantity of the units being purchased, should be greater than zero Note: Must not be all spaces or all zeros</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Amount in the smallest currency unit, i.e.: EUR is a 2-decimals currency, the value 1234 will result in EUR 12.34 KWD is a 3-decimals currency, the value 1234 will result in KWD 1.234 JPY is a zero-decimal currency, the value 1234 will result in JPY 1234</summary>
    [JsonProperty("taxAmount")]
    public long? TaxAmount { get; set; }

    /// <summary>tax percentage, in hundredths of a percent. For example, for a tax percentage of 21%, this field should be set to 2100. Omit if not applicable or not known.</summary>
    [JsonProperty("taxPercentage")]
    public decimal? TaxPercentage { get; set; }

    /// <summary>Indicates the line item unit of measure; for example: each, kit, pair, gallon, month, etc.</summary>
    [JsonProperty("unit")]
    public string? Unit { get; set; }
}
