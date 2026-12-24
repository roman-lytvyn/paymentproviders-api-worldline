using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MerchantAction
{
    /// <summary>Action merchants needs to take in the online payment process. Possible values are: REDIRECT - The customer needs to be redirected using the details found in redirectData SHOW_FORM - The customer needs to be shown a form with the fields found in formFields. You can submit the data entered by the user in a Complete payment request. SHOW_INSTRUCTIONS - The customer needs to be shown payment instruction using the details found in showData. Alternatively the instructions can be rendered by us using the instructionsRenderingData SHOW_TRANSACTION_RESULTS - The customer needs to be shown the transaction results using the details found in showData. Alternatively the instructions can be rendered by us using the instructionsRenderingData MOBILE_THREEDS_CHALLENGE - The customer needs to complete a challenge as part of the 3D Secure authentication inside your mobile app. The details contained in mobileThreeDSecureChallengeParameters need to be provided to the EMVco certified Mobile SDK as a challengeParameters object. CALL_THIRD_PARTY - The merchant needs to call a third party using the data found in thirdPartyData</summary>
    [JsonProperty("actionType")]
    public string? ActionType { get; set; }

    /// <summary>Mobile 3D Secure Challenge Parameters</summary>
    [JsonProperty("mobileThreeDSecureChallengeParameters")]
    public MobileThreeDSecureChallengeParameters? MobileThreeDSecureChallengeParameters { get; set; }

    /// <summary>Object containing all data needed to redirect the customer</summary>
    [JsonProperty("redirectData")]
    public RedirectData? RedirectData { get; set; }

    /// <summary>Object returned for the SHOW_FORM actionType.</summary>
    [JsonProperty("showFormData")]
    public ShowFormData? ShowFormData { get; set; }

    /// <summary>Object returned for the SHOW_INSTRUCTIONS actionType.</summary>
    [JsonProperty("showInstructionsData")]
    public ShowInstructionsData? ShowInstructionsData { get; set; }
}
