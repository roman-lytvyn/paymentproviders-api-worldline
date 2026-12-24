namespace PaymentProviders.Api.Worldline.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Worldline pre-production platform with the API key of a sandbox
/// account. They are skipped (not failed) when no key is configured, see <see cref="WorldlineTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static WorldlineApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static WorldlineApiClient Api
	{
		get
		{
			if (!WorldlineTestConfig.IsComplete)
				Assert.Ignore("Set WORLDLINE_API_KEY_ID, WORLDLINE_SECRET_API_KEY and WORLDLINE_MERCHANT_ID (or WORLDLINE_KEY_FILE) to the API key of a Worldline sandbox account to run the integration tests.");

			return _client ??= new WorldlineApiClient(new WorldlineApiSettings
			{
				ApiKeyId = WorldlineTestConfig.ApiKeyId!,
				SecretApiKey = WorldlineTestConfig.SecretApiKey!,
				MerchantId = WorldlineTestConfig.MerchantId!,
				Environment = WorldlineEnvironment.Sandbox,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Worldline accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(WorldlineResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Worldline refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(WorldlineResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(WorldlineResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>An order of a few euros with a reference no earlier run has used.</summary>
	protected static Order NewOrder() => new()
	{
		AmountOfMoney = new AmountOfMoney { Amount = 1000, CurrencyCode = WorldlineCurrencies.Eur },
		References = new OrderReferences { MerchantReference = Unique("order") }
	};

	/// <summary>Creates a hosted checkout and returns it.</summary>
	protected static async Task<CreateHostedCheckoutResponse> CreateHostedCheckoutAsync() =>
		Ok(await Api.HostedCheckout.CreateAsync(new CreateHostedCheckoutRequest
		{
			Order = NewOrder(),
			HostedCheckoutSpecificInput = new HostedCheckoutSpecificInput { ReturnUrl = "https://example.com/return", Locale = WorldlineLocales.EnGb }
		}));

	/// <summary>Creates a pre-authorized card payment with a test card and returns it.</summary>
	protected static async Task<PaymentResponse> CreateAuthorizedPaymentAsync()
	{
		var created = Ok(await Api.Payments.CreateAsync(new CreatePaymentRequest
		{
			Order = NewOrder(),
			CardPaymentMethodSpecificInput = new CardPaymentMethodSpecificInput
			{
				PaymentProductId = 1,
				AuthorizationMode = AuthorizationMode.PreAuthorization,
				SkipAuthentication = true,
				Card = new Card { CardNumber = "4567350000427977", CardholderName = "Jane Doe", Cvv = "123", ExpiryDate = "1230" }
			}
		}));
		Assert.That(created.Payment, Is.Not.Null);
		return created.Payment!;
	}
}
