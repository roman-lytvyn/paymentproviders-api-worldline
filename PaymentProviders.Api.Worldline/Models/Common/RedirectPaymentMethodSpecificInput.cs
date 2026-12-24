using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentMethodSpecificInput
{
    /// <summary>The specific payment option for the payment. To be used as a complement of the more generic paymentProductId (oney, banquecasino, cofidis), which allows to define a variation of the selected paymentProductId (ex: facilypay3x, banquecasino4x, cofidis3x-sansfrais, ...). List of modalities included in the payment product page.</summary>
    [JsonProperty("paymentOption")]
    public string? PaymentOption { get; set; }

    /// <summary>Object contains the inputs required to perform a bank transfer using payment product 11.</summary>
    [JsonProperty("paymentProduct11SpecificInput")]
    public RedirectPaymentProduct11SpecificInput? PaymentProduct11SpecificInput { get; set; }

    /// <summary>Object containing specific input for CadoCarte payments (Payment product ID 3103)</summary>
    [JsonProperty("paymentProduct3103SpecificInput")]
    public RedirectPaymentProduct3103SpecificInput? PaymentProduct3103SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Illicado payments (Payment product ID 3112)</summary>
    [JsonProperty("paymentProduct3112SpecificInput")]
    public RedirectPaymentProduct3112SpecificInput? PaymentProduct3112SpecificInput { get; set; }

    /// <summary>Object containing specific input for SpiritOfCadeau payments (Payment product ID 3116)</summary>
    [JsonProperty("paymentProduct3116SpecificInput")]
    public RedirectPaymentProduct3116SpecificInput? PaymentProduct3116SpecificInput { get; set; }

    /// <summary>Object containing specific input for PostFinancePay payments (Payment product ID 3203).</summary>
    [JsonProperty("paymentProduct3203SpecificInput")]
    public RedirectPaymentProduct3203SpecificInput? PaymentProduct3203SpecificInput { get; set; }

    /// <summary>BLIK (payment product 3204) specific details</summary>
    [JsonProperty("paymentProduct3204SpecificInput")]
    public RedirectPaymentProduct3204SpecificInput? PaymentProduct3204SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Klarna PayLater payment (Payment product ID 3302)</summary>
    [JsonProperty("paymentProduct3302SpecificInput")]
    public RedirectPaymentProduct3302SpecificInput? PaymentProduct3302SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Klarna payments (Payment product ID 3306)</summary>
    [JsonProperty("paymentProduct3306SpecificInput")]
    public RedirectPaymentProduct3306SpecificInput? PaymentProduct3306SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Klarna payments (Payment product ID 3307)</summary>
    [JsonProperty("paymentProduct3307SpecificInput")]
    public Dictionary<string, dynamic>? PaymentProduct3307SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Bizum payments</summary>
    [JsonProperty("paymentProduct5001SpecificInput")]
    public RedirectPaymentProduct5001SpecificInput? PaymentProduct5001SpecificInput { get; set; }

    /// <summary>Pledg (payment product 5300) specific details</summary>
    [JsonProperty("paymentProduct5300SpecificInput")]
    public RedirectPaymentProduct5300SpecificInput? PaymentProduct5300SpecificInput { get; set; }

    /// <summary>PAYONE Buy Now, Pay Later (payment product 5301) specific details</summary>
    [JsonProperty("paymentProduct5301SpecificInput")]
    public RedirectPaymentProduct5301SpecificInput? PaymentProduct5301SpecificInput { get; set; }

    /// <summary>Object containing specific input required for E-Voucher payments (Payment product ID 5402)</summary>
    [JsonProperty("paymentProduct5402SpecificInput")]
    public RedirectPaymentProduct5402SpecificInput? PaymentProduct5402SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Chèque-Vacances Connect payments via Limonetik (Payment product ID 5403)</summary>
    [JsonProperty("paymentProduct5403SpecificInput")]
    public RedirectPaymentProduct5403SpecificInput? PaymentProduct5403SpecificInput { get; set; }

    /// <summary>Object containing specific input for EPS payments (Payment product ID 5406)</summary>
    [JsonProperty("paymentProduct5406SpecificInput")]
    public RedirectPaymentProduct5406SpecificInput? PaymentProduct5406SpecificInput { get; set; }

    /// <summary>TWINT (payment product 5407) specific details</summary>
    [JsonProperty("paymentProduct5407SpecificInput")]
    public RedirectPaymentProduct5407SpecificInput? PaymentProduct5407SpecificInput { get; set; }

    /// <summary>Object containing specific input for Account to Account payments (Payment product ID 5408)</summary>
    [JsonProperty("paymentProduct5408SpecificInput")]
    public RedirectPaymentProduct5408SpecificInput? PaymentProduct5408SpecificInput { get; set; }

    /// <summary>iDealin3 (payment product 5410) specific details</summary>
    [JsonProperty("paymentProduct5410SpecificInput")]
    public RedirectPaymentProduct5410SpecificInput? PaymentProduct5410SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Chèque-Vacances Connect payments via ANCV (Payment product ID 5412)</summary>
    [JsonProperty("paymentProduct5412SpecificInput")]
    public RedirectPaymentProduct5412SpecificInput? PaymentProduct5412SpecificInput { get; set; }

    /// <summary>Object containing specific input for Cadhoc payments (Payment product ID 5601)</summary>
    [JsonProperty("paymentProduct5601SpecificInput")]
    public RedirectPaymentProduct5601SpecificInput? PaymentProduct5601SpecificInput { get; set; }

    /// <summary>Deprecated, this is no longer used.</summary>
    [JsonProperty("paymentProduct809SpecificInput")]
    public RedirectPaymentProduct809SpecificInput? PaymentProduct809SpecificInput { get; set; }

    /// <summary>Object containing specific input required for PayPal payments (Payment product ID 840)</summary>
    [JsonProperty("paymentProduct840SpecificInput")]
    public RedirectPaymentProduct840SpecificInput? PaymentProduct840SpecificInput { get; set; }

    /// <summary>Object containing specific input required for Wero payments (Payment product ID 900)</summary>
    [JsonProperty("paymentProduct900SpecificInput")]
    public RedirectPaymentProduct900SpecificInput? PaymentProduct900SpecificInput { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>Object containing browser specific redirection related data</summary>
    [JsonProperty("redirectionData")]
    public RedirectionData? RedirectionData { get; set; }

    /// <summary>true = the payment requires approval before the funds will be captured using the Approve payment or Capture payment API false = the payment does not require approval, and the funds will be captured automatically</summary>
    [JsonProperty("requiresApproval")]
    public bool? RequiresApproval { get; set; }

    /// <summary>ID of the token to use to create the payment.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>Indicates if this transaction should be tokenized true - Tokenize the transaction. false - Do not tokenize the transaction, unless it would be tokenized by other means such as auto-tokenization of recurring payments.</summary>
    [JsonProperty("tokenize")]
    public bool? Tokenize { get; set; }
}
