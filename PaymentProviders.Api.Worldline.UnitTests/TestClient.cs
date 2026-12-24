namespace PaymentProviders.Api.Worldline.UnitTests;

public static class TestClient
{
	public const string KeyId = "key-1";
	public const string Secret = "secret-1";
	public const string Merchant = "merchant 1";

	public static WorldlineApiClient Client(this StubHandler stub) =>
		new(new WorldlineApiSettings { ApiKeyId = KeyId, SecretApiKey = Secret, MerchantId = Merchant }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Does.StartWith("GCS v1HMAC:" + KeyId + ":"));
		Assert.That(request.Headers.Contains("Date"), Is.True);
		Assert.That(request.RequestUri!.Host, Is.EqualTo("payment.preprod.direct.worldline-solutions.com"));
		Assert.That(request.RequestUri.AbsolutePath, Does.StartWith("/v2/merchant%201/"));
	}
}
