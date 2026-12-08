using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class APIError
{
    /// <summary>Category the error belongs to. The category should give an indication of the type of error you are dealing with. Possible values: DIRECT_PLATFORM_ERROR - indicating that a functional error has occurred in the platform. PAYMENT_PLATFORM_ERROR - indicating that a functional error has occurred in the payment platform. IO_ERROR - indicating that a technical error has occurred within the payment platform or between the payment platform and third party systems.</summary>
    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Error code</summary>
    [JsonProperty("errorCode")]
    public string? ErrorCode { get; set; }

    /// <summary>HTTP status code for this error that can be used to determine the type of error</summary>
    [JsonProperty("httpStatusCode")]
    public long? HttpStatusCode { get; set; }

    /// <summary>ID of the error. This is a short human-readable message that briefly describes the error.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Human-readable error message that is not meant to be relayed to customer as it might tip off people who are trying to commit fraud</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Returned only if the error relates to a value that was missing or incorrect. Contains a location path to the value as a JSonata query. Some common examples: a.b selects the value of property b of root property a, a[1] selects the first element of the array in root property a, a[b='some value'] selects all elements of the array in root property a that have a property b with value 'some value'.</summary>
    [JsonProperty("propertyName")]
    public string? PropertyName { get; set; }

    /// <summary>Flag indicating if the request is retriable. Retriable requests mean that a technical error happened and that the same request can safely be sent again with a new idempotence key.</summary>
    [JsonProperty("retriable")]
    public bool? Retriable { get; set; }
}
