using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFieldValidators
{
    [JsonProperty("emailAddress")]
    public Dictionary<string, dynamic>? EmailAddress { get; set; }

    [JsonProperty("expirationDate")]
    public Dictionary<string, dynamic>? ExpirationDate { get; set; }

    [JsonProperty("fixedList")]
    public FixedListValidator? FixedList { get; set; }

    [JsonProperty("iban")]
    public Dictionary<string, dynamic>? Iban { get; set; }

    [JsonProperty("length")]
    public LengthValidator? Length { get; set; }

    [JsonProperty("luhn")]
    public Dictionary<string, dynamic>? Luhn { get; set; }

    [JsonProperty("range")]
    public RangeValidator? Range { get; set; }

    [JsonProperty("regularExpression")]
    public RegularExpressionValidator? RegularExpression { get; set; }

    [JsonProperty("termsAndConditions")]
    public Dictionary<string, dynamic>? TermsAndConditions { get; set; }
}
