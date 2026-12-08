using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Worldline.Transport;

/// <summary>Adds the <c>Date</c> and <c>Authorization: GCS v1HMAC</c> headers to every request.</summary>
internal sealed class WorldlineSigningHandler : DelegatingHandler
{
	private readonly string _keyId;
	private readonly byte[] _secret;

	public WorldlineSigningHandler(string keyId, string secret, HttpMessageHandler inner) : base(inner)
	{
		_keyId = keyId;
		_secret = Encoding.UTF8.GetBytes(secret);
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var date = DateTime.UtcNow.ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'", CultureInfo.InvariantCulture);
		request.Headers.TryAddWithoutValidation("Date", date);
		request.Headers.Authorization = new AuthenticationHeaderValue("GCS", "v1HMAC:" + _keyId + ":" + Sign(request, date));
		return base.SendAsync(request, cancellationToken);
	}

	private string Sign(HttpRequestMessage request, string date)
	{
		var text = new StringBuilder()
			.Append(request.Method.Method.ToUpperInvariant()).Append('\n')
			.Append(request.Content?.Headers.ContentType?.ToString() ?? "").Append('\n')
			.Append(date).Append('\n');

		var custom = request.Headers
			.Where(header => header.Key.StartsWith("X-GCS", StringComparison.OrdinalIgnoreCase))
			.Select(header => (Name: header.Key.ToLowerInvariant(), Value: string.Join(",", header.Value).Trim()))
			.OrderBy(header => header.Name, StringComparer.Ordinal);
		foreach (var (name, value) in custom)
			text.Append(name).Append(':').Append(value).Append('\n');

		text.Append(request.RequestUri!.LocalPath);
		if (!string.IsNullOrEmpty(request.RequestUri.Query))
			text.Append(Uri.UnescapeDataString(request.RequestUri.Query));
		text.Append('\n');

		using var hmac = new HMACSHA256(_secret);
		return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(text.ToString())));
	}
}
