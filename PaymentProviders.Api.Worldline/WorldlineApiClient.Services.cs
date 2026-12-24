using PaymentProviders.Api.Worldline.Services;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline;

public sealed partial class WorldlineApiClient
{
    public TokenizationService Tokenization { get; private set; } = null!;

    public HostedCheckoutService HostedCheckout { get; private set; } = null!;

    public HostedFieldsService HostedFields { get; private set; } = null!;

    public HostedTokenizationService HostedTokenization { get; private set; } = null!;

    public MandatesService Mandates { get; private set; } = null!;

    public MerchantBatchService MerchantBatch { get; private set; } = null!;

    public PaymentLinksService PaymentLinks { get; private set; } = null!;

    public PaymentsService Payments { get; private set; } = null!;

    public PreAuthorizationService PreAuthorization { get; private set; } = null!;

    public CapturesService Captures { get; private set; } = null!;

    public CompleteService Complete { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public SubsequentService Subsequent { get; private set; } = null!;

    public PayoutsService Payouts { get; private set; } = null!;

    public ProductGroupsService ProductGroups { get; private set; } = null!;

    public ProductsService Products { get; private set; } = null!;

    public ServicesService Services { get; private set; } = null!;

    public PrivacyPolicyService PrivacyPolicy { get; private set; } = null!;

    public SessionsService Sessions { get; private set; } = null!;

    public TokensService Tokens { get; private set; } = null!;

    public CofSeriesService CofSeries { get; private set; } = null!;

    public WebhooksService Webhooks { get; private set; } = null!;

    private void CreateServices(WorldlineTransport transport)
    {
        Tokenization = new TokenizationService(transport);
        HostedCheckout = new HostedCheckoutService(transport);
        HostedFields = new HostedFieldsService(transport);
        HostedTokenization = new HostedTokenizationService(transport);
        Mandates = new MandatesService(transport);
        MerchantBatch = new MerchantBatchService(transport);
        PaymentLinks = new PaymentLinksService(transport);
        Payments = new PaymentsService(transport);
        PreAuthorization = new PreAuthorizationService(transport);
        Captures = new CapturesService(transport);
        Complete = new CompleteService(transport);
        Refunds = new RefundsService(transport);
        Subsequent = new SubsequentService(transport);
        Payouts = new PayoutsService(transport);
        ProductGroups = new ProductGroupsService(transport);
        Products = new ProductsService(transport);
        Services = new ServicesService(transport);
        PrivacyPolicy = new PrivacyPolicyService(transport);
        Sessions = new SessionsService(transport);
        Tokens = new TokensService(transport);
        CofSeries = new CofSeriesService(transport);
        Webhooks = new WebhooksService(transport);
    }
}
