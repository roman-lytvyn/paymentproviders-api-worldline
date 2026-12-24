using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundEWalletMethodSpecificOutput
{
    [JsonProperty("paymentProduct840SpecificOutput")]
    public RefundPaymentProduct840SpecificOutput? PaymentProduct840SpecificOutput { get; set; }

    [JsonProperty("totalAmountPaid")]
    public long? TotalAmountPaid { get; set; }

    [JsonProperty("totalAmountRefunded")]
    public long? TotalAmountRefunded { get; set; }
}
