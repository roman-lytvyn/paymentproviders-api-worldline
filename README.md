# Worldline Direct API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fworldline?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/worldline/-/pipelines)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Worldline)](https://www.nuget.org/packages/PaymentProviders.Api.Worldline)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/worldline/-/blob/main/LICENSE)

A typed client for the [Worldline Direct API](https://docs.direct.worldline-solutions.com) (the former Ingenico
Connect platform): payments, refunds, hosted checkouts, payment links, tokens, payouts and webhooks.

- **Grouped by resource.** `client.Payments`, `client.Refunds`, `client.Hostedcheckouts`, each behind its own interface.
- **Requests are signed for you.** The `GCS v1HMAC` authorization header is added to every call.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Worldline's errors.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Worldline
```

## Quick start

Create an API key in the Worldline Merchant Portal under *Developer → Payment API*.

```csharp
var worldline = WorldlineApiClient.Create(apiKeyId, secretApiKey, merchantId);

var payment = await worldline.Payments.GetAsync(paymentId);

if (payment.IsSuccess)
    Console.WriteLine(payment.Value!.Status);
```

The client uses the sandbox by default. Pass `WorldlineEnvironment.Live` as the last argument for real payments.

## Webhooks

```csharp
var verifier = new WorldlineWebhookVerifier(new Dictionary<string, string> { [keyId] = webhookSecret });

if (verifier.Verify(request.Headers["X-GCS-KeyId"], request.Headers["X-GCS-Signature"], body))
{
    var webhook = WorldlineWebhookVerifier.Parse(body);
    Console.WriteLine($"{webhook.Type}: {webhook.Payment?.Id}");
}
```

## License

MIT. See [LICENSE](LICENSE).
