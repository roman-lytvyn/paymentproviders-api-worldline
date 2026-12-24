# Worldline Direct API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fworldline?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/worldline/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fworldline%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/worldline/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Worldline)](https://www.nuget.org/packages/PaymentProviders.Api.Worldline)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/worldline/-/blob/main/LICENSE)

A typed client for the [Worldline Direct API](https://docs.direct.worldline-solutions.com) (the former Ingenico
Connect platform): payments, refunds, hosted checkouts, payment links, tokens, payouts and webhooks.

- **Grouped by resource.** `client.Payments`, `client.Refunds`, `client.HostedCheckout`, each behind its own interface.
- **Requests are signed for you.** The `GCS v1HMAC` authorization header is added to every call.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Worldline's errors.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Worldline
```

## Quick start

1. Sign in to the Worldline [Merchant Portal](https://merchant-portal.preprod.worldline-solutions.com) (the test portal, for tests; the live one is [here](https://merchant-portal.worldline-solutions.com)).
2. Open Developer > Payment API, click Add API Key and copy the key id and the secret API key (the secret is shown only once). The merchant id (PSPID)
   is shown in the portal header. See
   [Authentication](https://docs.direct.worldline-solutions.com/en/integration/api-developer-guide/authentication).
3. Create the client:

```csharp
var worldline = WorldlineApiClient.Create(apiKeyId, secretApiKey, merchantId);

var payment = await worldline.Payments.GetAsync(paymentId);

if (payment.IsSuccess)
    Console.WriteLine(payment.Value!.Status);
```

The client uses the sandbox by default. Pass `WorldlineEnvironment.Live` as the last argument for real payments.

Fixed values come as constants: `WorldlineCurrencies.Eur`, `WorldlineCountries.Nl`, `WorldlineLocales.EnGb`, `PaymentStatus.Captured`, `HostedCheckoutStatus.InProgress` and more, all in `PaymentProviders.Api.Worldline.Models`.

## Webhooks

```csharp
var verifier = new WorldlineWebhookVerifier(new Dictionary<string, string> { [keyId] = webhookSecret });

if (verifier.Verify(request.Headers["X-GCS-KeyId"], request.Headers["X-GCS-Signature"], body))
{
    var webhook = WorldlineWebhookVerifier.Parse(body);
    Console.WriteLine($"{webhook.Type}: {webhook.Payment?.Id}");
}
```

## Running the tests

The unit tests need no Worldline account:

```
dotnet test PaymentProviders.Api.Worldline.UnitTests
```

The integration tests call the Worldline pre-production platform. Provide the API key ID, the secret API key and the merchant
ID of a sandbox account through the WORLDLINE_API_KEY_ID, WORLDLINE_SECRET_API_KEY and WORLDLINE_MERCHANT_ID environment
variables (or a JSON file with apiKeyId, secretApiKey and merchantId members, named by WORLDLINE_KEY_FILE) and run:

```
dotnet test PaymentProviders.Api.Worldline.IntegrationTests
```

Without a key these tests are skipped. The webhook test additionally needs WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN: it asks
Worldline to send a test webhook to a public inbox and waits for the real delivery. When WORLDLINE_WEBHOOK_KEY_ID and
WORLDLINE_WEBHOOK_SECRET are set, the signature of the delivery is checked as well.

Every endpoint of the client is called, or listed with the reason in SandboxLimits.cs; the run writes
`endpoints.txt`, which feeds the endpoints badge above. Webhook event types that a test cannot trigger are listed with their
reason in WebhookLimits.cs.

## License

MIT. See [LICENSE](LICENSE).
