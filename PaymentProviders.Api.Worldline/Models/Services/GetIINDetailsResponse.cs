using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetIINDetailsResponse
{
    /// <summary>Indicates whether the card is an Enterprise / Commercial card or not</summary>
    [JsonProperty("cardCorporateIndicator")]
    public bool? CardCorporateIndicator { get; set; }

    [JsonProperty("cardEffectiveDate")]
    public string? CardEffectiveDate { get; set; }

    /// <summary>Indicator of existence of a card effective date</summary>
    [JsonProperty("cardEffectiveDateIndicator")]
    public bool? CardEffectiveDateIndicator { get; set; }

    /// <summary>PAN type sent dpan Digital PAN pan Real PAN</summary>
    [JsonProperty("cardPanType")]
    public string? CardPanType { get; set; }

    /// <summary>Product code of the card</summary>
    [JsonProperty("cardProductCode")]
    public string? CardProductCode { get; set; }

    /// <summary>Product name of the card</summary>
    [JsonProperty("cardProductName")]
    public string? CardProductName { get; set; }

    /// <summary>Profile name of the card which is displayed on payment electronic ticket in accordance with MPADS requirements commercial Business card credit Credit card debit Debit card prepaid Prepaid card</summary>
    [JsonProperty("cardProductUsageLabel")]
    public string? CardProductUsageLabel { get; set; }

    /// <summary>Network name associated with the card that is informational only and not to be coded against AmericanExpress American Express scheme Bancontact Bancontact scheme Cb Cartes Bancaires scheme Cup China UnionPay scheme Dankort Dankort scheme DinersDiscover Diners Discover scheme Eftpos eftpos scheme Jcb Japan Credit Bureau scheme Mastercard Mastercard scheme Oney Oney scheme Uatp Universal Air Travel Plan scheme Visa Visa scheme</summary>
    [JsonProperty("cardScheme")]
    public string? CardScheme { get; set; }

    /// <summary>The card's type as categorised by the payment method. Possible values are: Credit Debit Prepaid</summary>
    [JsonProperty("cardType")]
    public string? CardType { get; set; }

    /// <summary>List of IIN details</summary>
    [JsonProperty("coBrands")]
    public List<IINDetail>? CoBrands { get; set; }

    /// <summary>The ISO 3166-1 alpha-2 country code of the card issuer. If we do not know the country of the card issuer, then the countryCode will return the value '99'.</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>Populated only if you submitted a payment context. true - The payment product is allowed in the submitted context. false - The payment product is not allowed in the submitted context. Note that in this case, none of the brands of the card will be allowed in the submitted context.</summary>
    [JsonProperty("isAllowedInContext")]
    public bool? IsAllowedInContext { get; set; }

    /// <summary>Issuer code of the card</summary>
    [JsonProperty("issuerCode")]
    public string? IssuerCode { get; set; }

    /// <summary>Issuer name of the card</summary>
    [JsonProperty("issuerName")]
    public string? IssuerName { get; set; }

    /// <summary>Code that identifies the principal member within an issuer group</summary>
    [JsonProperty("issuerPrincipalMemberCode")]
    public string? IssuerPrincipalMemberCode { get; set; }

    /// <summary>Name that identifies the principal member within an issuer group</summary>
    [JsonProperty("issuerPrincipalMemberName")]
    public string? IssuerPrincipalMemberName { get; set; }

    /// <summary>Region code of the card issuer 1 USA: California, Hawaii, Nevada 2 USA: West except California, Hawaii, Nevada 3 USA: Central North 4 USA: Central South 5 USA: Great Lakes states 6 USA: South East 7 USA: Extreme North East 8 USA: North East 9 USA: Florida and Georgia a Canada b South America c Oceania and Asia d Europe e Africa and Middle East</summary>
    [JsonProperty("issuerRegionCode")]
    public string? IssuerRegionCode { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code in which the card has been issued</summary>
    [JsonProperty("issuingCountryCode")]
    public string? IssuingCountryCode { get; set; }

    /// <summary>Maximum length of the PAN</summary>
    [JsonProperty("panLengthMax")]
    public long? PanLengthMax { get; set; }

    /// <summary>Minimal length of the PAN</summary>
    [JsonProperty("panLengthMin")]
    public long? PanLengthMin { get; set; }

    /// <summary>Indicates whether the PAN is controlled with Lühn Key algorithm</summary>
    [JsonProperty("panLuhnCheck")]
    public bool? PanLuhnCheck { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>Indicates whether the card is a virtual card</summary>
    [JsonProperty("virtualCardIndicator")]
    public bool? VirtualCardIndicator { get; set; }
}
