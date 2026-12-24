namespace PaymentProviders.Api.Worldline.IntegrationTests;

/// <summary>Calls of the resources a sandbox account can exercise without a payer completing a checkout.</summary>
public class ResourceTests : TestsBase
{
	[Test]
	public async Task Connection_IsOk()
	{
		Assert.That(Ok(await Api.Services.TestConnectionAsync()).Result, Is.EqualTo("OK"));
	}

	[Test]
	public async Task Products_CanBeListedAndRead()
	{
		var options = new ProductsGetPaymentProductsOptions { CountryCode = WorldlineCountries.Nl, CurrencyCode = WorldlineCurrencies.Eur };
		var products = Ok(await Api.Products.GetPaymentProductsAsync(options));
		Assert.That(products.PaymentProducts, Is.Not.Empty);

		var id = products.PaymentProducts![0].Id!.Value.ToString();
		Ok(await Api.Products.GetPaymentProductAsync(id, new ProductsGetPaymentProductOptions { CountryCode = WorldlineCountries.Nl, CurrencyCode = WorldlineCurrencies.Eur }));
		Ok(await Api.ProductGroups.GetProductGroupsAsync(new ProductGroupsGetProductGroupsOptions { CountryCode = WorldlineCountries.Nl, CurrencyCode = WorldlineCurrencies.Eur }));
	}

	[Test]
	public async Task PrivacyPolicy_CanBeRead()
	{
		Ok(await Api.PrivacyPolicy.GetPrivacyPolicyAsync());
	}

	[Test]
	public async Task HostedCheckout_CanBeCreatedAndRead()
	{
		var created = await CreateHostedCheckoutAsync();
		Assert.That(created.HostedCheckoutId, Is.Not.Empty);

		var read = Ok(await Api.HostedCheckout.GetAsync(created.HostedCheckoutId!));
		Assert.That(read.Status, Is.EqualTo(HostedCheckoutStatus.InProgress));
	}

	[Test]
	public async Task PaymentLink_CanBeCreatedReadAndCancelled()
	{
		var created = Ok(await Api.PaymentLinks.CreateAsync(new CreatePaymentLinkRequest
		{
			Order = NewOrder(),
			PaymentLinkSpecificInput = new PaymentLinkSpecificInput { Description = "Test link", RecipientName = "Jane Doe", ExpirationDate = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'") }
		}));
		Assert.That(created.PaymentLinkId, Is.Not.Empty);

		Assert.That(Ok(await Api.PaymentLinks.GetPaymentLinkByIdAsync(created.PaymentLinkId!)).Status, Is.EqualTo(PaymentLinkStatus.Active));

		var cancelled = await Api.PaymentLinks.CancelPaymentLinkByIdAsync(created.PaymentLinkId!);
		Assert.That(cancelled.IsSuccess, Is.True, Describe(cancelled));
	}

	[Test]
	public async Task HostedTokenization_CanBeCreatedAndRead()
	{
		var created = Ok(await Api.HostedTokenization.CreateAsync(new CreateHostedTokenizationRequest { Locale = WorldlineLocales.EnGb }));
		Assert.That(created.HostedTokenizationId, Is.Not.Empty);

		Ok(await Api.HostedTokenization.GetAsync(created.HostedTokenizationId!));
	}

	[Test]
	public async Task HostedFieldsSession_CanBeCreatedAndRead()
	{
		var created = Ok(await Api.HostedFields.CreateAsync(new CreateHostedFieldsSessionRequest { Locale = WorldlineLocales.EnGb }));
		Assert.That(created.HostedFieldsSessionId, Is.Not.Empty);

		Ok(await Api.HostedFields.GetAsync(created.HostedFieldsSessionId!));
	}

	[Test]
	public async Task CardNumber_CanBeLookedUp()
	{
		var details = Ok(await Api.Services.GetIINDetailsAsync(new GetIINDetailsRequest { Bin = "424242" }));
		Assert.That(details.PaymentProductId, Is.Not.Null);
	}

	[Test]
	public async Task Payment_CanBeAuthorizedReadCapturedAndRefunded()
	{
		var payment = await CreateAuthorizedPaymentAsync();
		Assert.That(payment.Id, Is.Not.Empty);

		Assert.That(Ok(await Api.Payments.GetAsync(payment.Id!)).Id, Is.EqualTo(payment.Id));
		Ok(await Api.Payments.GetPaymentDetailsAsync(payment.Id!));

		Ok(await Api.Payments.CaptureAsync(payment.Id!, new CapturePaymentRequest { Amount = 1000, IsFinal = true }));
		Ok(await Api.Captures.GetAsync(payment.Id!));
		Ok(await Api.Refunds.GetAsync(payment.Id!));
	}

	[Test]
	public async Task Payment_CanBeAuthorizedAndCancelled()
	{
		var payment = await CreateAuthorizedPaymentAsync();

		Ok(await Api.Payments.CancelAsync(payment.Id!, new CancelPaymentRequest()));
	}

	[Test]
	public async Task Webhook_CredentialsAreChecked()
	{
		var unknown = Ok(await Api.Webhooks.ValidateWebhookCredentialsAsync(new ValidateCredentialsRequest { Key = "unknown", Secret = "unknown" }));
		Assert.That(unknown.Result, Is.EqualTo("Invalid"));
	}

	[Test]
	public async Task UnknownPayment_IsRefused()
	{
		Refused(await Api.Payments.GetAsync("0000000000"));
	}

	[Test]
	public async Task UnknownHostedCheckout_IsRefused()
	{
		Refused(await Api.HostedCheckout.GetAsync("00000000-0000-0000-0000-000000000000"));
	}
}
