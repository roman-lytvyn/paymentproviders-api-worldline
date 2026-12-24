using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Worldline.UnitTests;

public class RequestTests
{
	[Test]
	public async Task SignsTheRequestWithTheDocumentedStringToSign()
	{
		var stub = new StubHandler();
		await stub.Client().Payments.GetAsync("pay-1");

		var request = stub.Requests.Single();
		var date = request.Headers.GetValues("Date").Single();
		var toSign = $"GET\n\n{date}\n/v2/merchant 1/payments/pay-1\n";
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(TestClient.Secret));
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(toSign)));

		Assert.That(request.Headers.Authorization!.Parameter, Is.EqualTo($"v1HMAC:{TestClient.KeyId}:{expected}"));
	}

	[Test]
	public void RefusesMissingCredentials()
	{
		Assert.Throws<ArgumentException>(() => new WorldlineApiClient(new WorldlineApiSettings { ApiKeyId = "a", SecretApiKey = "b" }));
	}

	[Test]
	public void CreateUsesTheLivePlatformWhenAsked()
	{
		Assert.That(new WorldlineApiSettings { Environment = WorldlineEnvironment.Live }.ResolveBaseUrl(), Is.EqualTo("https://payment.direct.worldline-solutions.com"));
	}
}
