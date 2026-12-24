using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFieldFormElement
{
    /// <summary>Type of form element to be used. The following types can be returned: text - A normal text input field list - A list of values that the customer needs to choose from, is detailed in the valueMapping array currency - Currency fields should be split into two fields, with the second one being specifically for the cents boolean - Boolean fields should offer the customer a choice, like accepting the terms and conditions of a product. date - let the customer pick a date.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("valueMapping")]
    public List<ValueMappingElement>? ValueMapping { get; set; }
}
