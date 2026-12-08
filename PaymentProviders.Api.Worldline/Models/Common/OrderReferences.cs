using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class OrderReferences
{
    /// <summary>Deprecated : It is recommended to use the new merchantReconciliationReference for the same usage, and the new softDescriptor on top only in case you start needing another specific value to be pushed to the cardholder statement.</summary>
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    /// <summary>It allows you to store additional information for the transaction. This is typically used in case you need additional data field on top of the other ones, such as merchantAdditionalReference. This data is not sent to the acquirer, and is used for reporting purpose.</summary>
    [JsonProperty("merchantComment")]
    public string? MerchantComment { get; set; }

    /// <summary>It allows you to store additional parameters for the transaction in the format you prefer (e.g.-&amp;gt; key-value query string, JSON, etc.) These parameters are then echoed back to you in API GET calls and Webhook notifications. This field must not contain any personal data.</summary>
    [JsonProperty("merchantParameters")]
    public string? MerchantParameters { get; set; }

    /// <summary>It allows you to store additional information for the transaction. This is sent to the acquirer (if it accepts it), and is typically to be used for reconciliation purpose . As this information appears in reporting, please do not encode any sensitive data.</summary>
    [JsonProperty("merchantReconciliationReference")]
    public string? MerchantReconciliationReference { get; set; }

    /// <summary>Your unique reference of the transaction that is also returned in our report files. This is almost always used for your reconciliation of our report files. It is highly recommended to provide a single MerchantReference per unique order on your side</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>An identifier for a group of transactions. This reference helps to link multiple related transactions together, facilitating easier reconciliation and tracking.</summary>
    [JsonProperty("operationGroupReference")]
    public string? OperationGroupReference { get; set; }

    /// <summary>Descriptive text that is used towards to customer, either during an online checkout at a third party and/or on the statement of the customer. For card transactions this is usually referred to as a Soft Descriptor. The maximum allowed length varies per card acquirer: AIB - 22 characters American Express - 25 characters Atos Origin BNP - 15 characters Barclays - 25 characters Catella - 22 characters CBA - 20 characters Elavon - 25 characters First Data - 25 characters INICIS (INIPAY) - 22-30 characters JCB - 25 characters Merchant Solutions - 22-25 characters Payvision (EU &amp;amp; HK) - 25 characters SEB Euroline - 22 characters Sub1 Argentina - 15 characters Wells Fargo - 25 characters Note that we advise you to use 22 characters as the max length as beyond this our experience is that issuers will start to truncate. We currently also only allow per API call overrides for AIB and Barclays For alternative payment products the maximum allowed length varies per payment product: 402 e-Przelewy - 30 characters 404 INICIS - 80 characters 802 Nordea ePayment Finland - 234 characters 809 iDeal - 32 characters 836 SOFORT - 42 characters 840 PayPal - 127 characters 841 WebMoney - 175 characters 849 Yandex - 64 characters 861 Alipay - 256 characters 863 WeChat Pay - 32 characters 880 BOKU - 20 characters 8580 Qiwi - 255 characters 1504 Konbini - 80 characters All other payment products do not support a descriptor.</summary>
    [JsonProperty("softDescriptor")]
    public string? SoftDescriptor { get; set; }

    /// <summary>Creditor Reference to use where applicable for invoicing related to the transaction, in accordance with ISO 11649. Might require merchant specific setup to enable and is subject to agreement with the acquirer.</summary>
    [JsonProperty("structuredCreditorReference")]
    public string? StructuredCreditorReference { get; set; }
}
