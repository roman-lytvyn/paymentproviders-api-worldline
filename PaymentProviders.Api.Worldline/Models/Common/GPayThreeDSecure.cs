using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GPayThreeDSecure
{
    /// <summary>Dimensions of the challenge window that potentially will be displayed to the customer. The challenge content is formatted to appropriately render in this window to provide the best possible user experience. Preconfigured sizes are width x height in pixels of the window displayed in the customer browser window. Possible values are 250x400 (default) 390x400 500x600 600x400 full-screen</summary>
    [JsonProperty("challengeCanvasSize")]
    public string? ChallengeCanvasSize { get; set; }

    /// <summary>Allows you to indicate if you want the customer to be challenged for extra security on this transaction. Possible values: no-preference - You have no preference whether or not to challenge the customer (default) no-challenge-requested - you prefer the cardholder not to be challenged challenge-requested - you prefer the customer to be challenged challenge-required - you require the customer to be challenged no-challenge-requested-risk-analysis-performed – letting the issuer know that you have already assessed the transaction with fraud prevention tool no-challenge-requested-data-share-only – sharing data only with the DS no-challenge-requested-consumer-authentication-performed – authentication already happened at your side – when login in to your website no-challenge-requested-use-whitelist-exemption – cardholder has whitelisted you at with the issuer challenge-requested-whitelist-prompt-requested – cardholder is trying to whitelist you request-scoring-without-connecting-to-acs – sending information to CB DS for a fraud scoring</summary>
    [JsonProperty("challengeIndicator")]
    public string? ChallengeIndicator { get; set; }

    /// <summary>In PSD2, the ExemptionRequest field is used by merchants requesting an exemption when not using authentication on a transaction, in order to keep the conversion up. none = No exemption requested transaction-risk-analysis = Fraud analysis has been done already by your own fraud module and transaction scored as low risk low-value = Bellow 30 euros whitelist = The cardholder has whitelisted you with their issuer</summary>
    [JsonProperty("exemptionRequest")]
    public string? ExemptionRequest { get; set; }

    /// <summary>Object containing browser specific redirection related data</summary>
    [JsonProperty("redirectionData")]
    public RedirectionData? RedirectionData { get; set; }

    /// <summary>true = 3D Secure authentication will be skipped for this transaction. This setting should be used when isRecurring is set to true and recurringPaymentSequenceIndicator is set to &amp;quot;recurring&amp;quot; false = 3D Secure authentication will not be skipped for this transaction Note: This is only possible if your account in our system is setup for 3D Secure authentication and if your configuration in our system allows you to override it per transaction</summary>
    [JsonProperty("skipAuthentication")]
    public bool? SkipAuthentication { get; set; }

    /// <summary>true = Soft Decline retry mechanism will be skipped for this transaction. The transaction will result in &amp;quot;Authorization Declined&amp;quot; status. This setting should be used when skipAuthentication is set to true and the merchant does not want to use Soft Decline retry mechanism. false = Soft Decline retry mechanism will not be skipped for this transaction. Note: skipSoftDecline defaults to false if empty. This is only possible if your account in our system is setup for 3D Secure authentication and if your configuration in our system allows you to override it per transaction.</summary>
    [JsonProperty("skipSoftDecline")]
    public bool? SkipSoftDecline { get; set; }
}
