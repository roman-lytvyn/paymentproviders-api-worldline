using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreateHostedTokenizationRequest
{
    /// <summary>Indicate if the tokenization form should contain a checkbox asking the user to give consent for storing their information for future payments. If this parameter is false or missing, you should ask the user yourself and provide their answer when submitting the Tokenizer in your JavaScript code. To pass this choice set the submitTokenization function's parameter storePermanently to false, if you choose not to store the token for subsequent payments, or to true otherwise.</summary>
    [JsonProperty("askConsumerConsent")]
    public bool? AskConsumerConsent { get; set; }

    [JsonProperty("creditCardSpecificInput")]
    public CreditCardSpecificInputHostedTokenization? CreditCardSpecificInput { get; set; }

    /// <summary>Locale used in the GUI towards the consumer.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The origin of the merchant site. This is used to prevent the HTP iframe from being embedded by other origins.</summary>
    [JsonProperty("origin")]
    public string? Origin { get; set; }

    /// <summary>Contains the payment product ids that will be used for manipulating the payment products available for the payment to the customer.</summary>
    [JsonProperty("paymentProductFilters")]
    public PaymentProductFiltersHostedTokenization? PaymentProductFilters { get; set; }

    /// <summary>String containing comma separated tokens (no spaces) associated with the customer of this hosted session. Valid tokens will be used to present the customer the option to re-use previously used payment details. This means the customer for instance does not have to re-enter their card details again, which a big plus when the customer is using their mobile phone to complete the operation.</summary>
    [JsonProperty("tokens")]
    public string? Tokens { get; set; }

    /// <summary>You can force the use of a custom template by specifying it in the variant field. This allows you to test out the effect of certain changes to your payment pages in a controlled manner. Please note that you need to specify the filename of the template or customization.</summary>
    [JsonProperty("variant")]
    public string? Variant { get; set; }
}
