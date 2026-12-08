using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ProtectionEligibility
{
    /// <summary>Eligible - Merchant is protected by PayPal's Seller Protection Policy for Unauthorized Payment and Item Not Received PartiallyEligible - Merchant is protected by PayPal's Seller Protection Policy for Item Not Received Ineligible — Merchant is not protected under the Seller Protection Policy</summary>
    [JsonProperty("eligibility")]
    public string? Eligibility { get; set; }

    /// <summary>ItemNotReceivedEligible - Merchant is protected by PayPal's Seller Protection Policy for Item Not Received UnauthorizedPaymentEligible - Merchant is protected by PayPal's Seller Protection Policy for Unauthorized Payment Ineligible - Merchant is not protected under the Seller Protection Policy</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
