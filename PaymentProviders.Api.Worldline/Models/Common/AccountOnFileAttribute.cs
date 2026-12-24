using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AccountOnFileAttribute
{
    /// <summary>Name of the key or property</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    [JsonProperty("mustWriteReason")]
    public string? MustWriteReason { get; set; }

    /// <summary>Possible values: READ_ONLY - attribute cannot be updated and should be presented in that way to the user CAN_WRITE - attribute can be updated and should be presented as an editable field, for example an expiration date that will expire very soon MUST_WRITE - attribute should be updated and must be presented as an editable field, for example an expiration date that has already expired Any updated values that are entered for CAN_WRITE or MUST_WRITE will be used to update the values stored in the token.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Value of the key or property</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
