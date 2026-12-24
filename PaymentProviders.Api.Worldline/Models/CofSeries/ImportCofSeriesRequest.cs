using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ImportCofSeriesRequest
{
    /// <summary>Object containing card details, which should be used if a tokenID is not provided.</summary>
    [JsonProperty("card")]
    public CardDataWithoutCvv? Card { get; set; }

    /// <summary>Three-letter ISO currency code representing the currency for the initial payment.</summary>
    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }

    /// <summary>Object containing Network Token details</summary>
    [JsonProperty("networkTokenData")]
    public NetworkTokenData? NetworkTokenData { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>Scheme Reference Data (SRD) used for scheme-level routing or identification.</summary>
    [JsonProperty("schemeReferenceData")]
    public string? SchemeReferenceData { get; set; }

    /// <summary>When a company decides to operate as a payment facilitator, it obtains a payment facilitator account from an acquirer and aggregates payment transactions for its merchant portfolio through that account. For this reason, payment facilitators’ merchant customers are known as submerchants.</summary>
    [JsonProperty("subMerchant")]
    public SubMerchant? SubMerchant { get; set; }

    /// <summary>ID of the token to use to create the payment series.</summary>
    [JsonProperty("tokenId")]
    public string? TokenId { get; set; }

    /// <summary>The Transaction Link Identifier (TLID) of the original Consumer-Initiated Transaction (CIT).</summary>
    [JsonProperty("transactionLinkIdentifier")]
    public string? TransactionLinkIdentifier { get; set; }
}
