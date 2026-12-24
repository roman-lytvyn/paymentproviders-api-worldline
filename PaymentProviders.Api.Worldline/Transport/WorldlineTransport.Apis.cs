using System;
using System.Net.Http;
using PaymentProviders.Api.Worldline.Services.Api;
using Refit;

namespace PaymentProviders.Api.Worldline.Transport;

internal sealed partial class WorldlineTransport
{
    internal IWorldlineTokenizationApi TokenizationApi { get; private set; } = null!;
    internal IWorldlineHostedCheckoutApi HostedCheckoutApi { get; private set; } = null!;
    internal IWorldlineHostedFieldsApi HostedFieldsApi { get; private set; } = null!;
    internal IWorldlineHostedTokenizationApi HostedTokenizationApi { get; private set; } = null!;
    internal IWorldlineMandatesApi MandatesApi { get; private set; } = null!;
    internal IWorldlineMerchantBatchApi MerchantBatchApi { get; private set; } = null!;
    internal IWorldlinePaymentLinksApi PaymentLinksApi { get; private set; } = null!;
    internal IWorldlinePaymentsApi PaymentsApi { get; private set; } = null!;
    internal IWorldlinePreAuthorizationApi PreAuthorizationApi { get; private set; } = null!;
    internal IWorldlineCapturesApi CapturesApi { get; private set; } = null!;
    internal IWorldlineCompleteApi CompleteApi { get; private set; } = null!;
    internal IWorldlineRefundsApi RefundsApi { get; private set; } = null!;
    internal IWorldlineSubsequentApi SubsequentApi { get; private set; } = null!;
    internal IWorldlinePayoutsApi PayoutsApi { get; private set; } = null!;
    internal IWorldlineProductGroupsApi ProductGroupsApi { get; private set; } = null!;
    internal IWorldlineProductsApi ProductsApi { get; private set; } = null!;
    internal IWorldlineServicesApi ServicesApi { get; private set; } = null!;
    internal IWorldlinePrivacyPolicyApi PrivacyPolicyApi { get; private set; } = null!;
    internal IWorldlineSessionsApi SessionsApi { get; private set; } = null!;
    internal IWorldlineTokensApi TokensApi { get; private set; } = null!;
    internal IWorldlineCofSeriesApi CofSeriesApi { get; private set; } = null!;
    internal IWorldlineWebhooksApi WebhooksApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        TokenizationApi = RestService.For<IWorldlineTokenizationApi>(client("default"), refitSettings);
        HostedCheckoutApi = RestService.For<IWorldlineHostedCheckoutApi>(client("default"), refitSettings);
        HostedFieldsApi = RestService.For<IWorldlineHostedFieldsApi>(client("default"), refitSettings);
        HostedTokenizationApi = RestService.For<IWorldlineHostedTokenizationApi>(client("default"), refitSettings);
        MandatesApi = RestService.For<IWorldlineMandatesApi>(client("default"), refitSettings);
        MerchantBatchApi = RestService.For<IWorldlineMerchantBatchApi>(client("default"), refitSettings);
        PaymentLinksApi = RestService.For<IWorldlinePaymentLinksApi>(client("default"), refitSettings);
        PaymentsApi = RestService.For<IWorldlinePaymentsApi>(client("default"), refitSettings);
        PreAuthorizationApi = RestService.For<IWorldlinePreAuthorizationApi>(client("default"), refitSettings);
        CapturesApi = RestService.For<IWorldlineCapturesApi>(client("default"), refitSettings);
        CompleteApi = RestService.For<IWorldlineCompleteApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<IWorldlineRefundsApi>(client("default"), refitSettings);
        SubsequentApi = RestService.For<IWorldlineSubsequentApi>(client("default"), refitSettings);
        PayoutsApi = RestService.For<IWorldlinePayoutsApi>(client("default"), refitSettings);
        ProductGroupsApi = RestService.For<IWorldlineProductGroupsApi>(client("default"), refitSettings);
        ProductsApi = RestService.For<IWorldlineProductsApi>(client("default"), refitSettings);
        ServicesApi = RestService.For<IWorldlineServicesApi>(client("default"), refitSettings);
        PrivacyPolicyApi = RestService.For<IWorldlinePrivacyPolicyApi>(client("default"), refitSettings);
        SessionsApi = RestService.For<IWorldlineSessionsApi>(client("default"), refitSettings);
        TokensApi = RestService.For<IWorldlineTokensApi>(client("default"), refitSettings);
        CofSeriesApi = RestService.For<IWorldlineCofSeriesApi>(client("default"), refitSettings);
        WebhooksApi = RestService.For<IWorldlineWebhooksApi>(client("default"), refitSettings);
    }
}
