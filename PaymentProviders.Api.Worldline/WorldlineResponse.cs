using System.Net;

namespace PaymentProviders.Api.Worldline;

/// <summary>The outcome of one Worldline call. API errors are returned here, not thrown.</summary>
public partial class WorldlineResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Worldline returned, when the call failed.</summary>
	public WorldlineError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
