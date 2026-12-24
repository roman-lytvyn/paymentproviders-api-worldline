using System.Collections.Concurrent;

namespace PaymentProviders.Api.Worldline.IntegrationTests;

/// <summary>Remembers every request the tests send and the status Worldline answered with.</summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Method, string Path, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = await base.SendAsync(request, cancellationToken);
		Calls.Enqueue((request.Method.Method, WithoutMerchantPrefix(request.RequestUri!.AbsolutePath), (int)response.StatusCode));
		return response;
	}

	/// <summary>Every address starts with the API version and the merchant ID, which the endpoints of the client do not name.</summary>
	private static string WithoutMerchantPrefix(string path)
	{
		var parts = path.Split(new[] { '/' }, 4);
		return parts.Length == 4 && parts[1] == "v2" ? "/" + parts[3] : path;
	}
}
