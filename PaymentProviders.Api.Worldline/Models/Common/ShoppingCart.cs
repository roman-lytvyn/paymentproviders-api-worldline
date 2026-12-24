using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ShoppingCart
{
    [JsonProperty("amountBreakdown")]
    public List<AmountBreakdown>? AmountBreakdown { get; set; }

    /// <summary>Object containing information on purchased gift card(s)</summary>
    [JsonProperty("giftCardPurchase")]
    public GiftCardPurchase? GiftCardPurchase { get; set; }

    /// <summary>The customer is pre-ordering one or more items</summary>
    [JsonProperty("isPreOrder")]
    public bool? IsPreOrder { get; set; }

    /// <summary>Shopping cart data</summary>
    [JsonProperty("items")]
    public List<LineItem>? Items { get; set; }

    /// <summary>Date (YYYYMMDD) when the preordered item becomes available</summary>
    [JsonProperty("preOrderItemAvailabilityDate")]
    public string? PreOrderItemAvailabilityDate { get; set; }

    /// <summary>Indicates whether the cardholder is reordering previously purchased item(s) true = the customer is re-ordering at least one of the items again false = this is the first time the customer is ordering these items</summary>
    [JsonProperty("reOrderIndicator")]
    public bool? ReOrderIndicator { get; set; }
}
