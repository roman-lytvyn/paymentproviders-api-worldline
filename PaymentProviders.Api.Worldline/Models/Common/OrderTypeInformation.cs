using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class OrderTypeInformation
{
    /// <summary>Possible values are: physical (tangible goods shipped to the customers) digital (digital services like ebooks, streaming...)</summary>
    [JsonProperty("purchaseType")]
    public string? PurchaseType { get; set; }

    /// <summary>Identifies the type of transaction being authenticated. Possible values are: purchase = The purpose of the transaction is to purchase goods or services (Default) check-acceptance = The purpose of the transaction is to accept a 'check'/'cheque' account-funding = The purpose of the transaction is to fund an account quasi-cash = The purpose of the transaction is to buy a quasi cash type product that is representative of actual cash such as money orders, traveler's checks, foreign currency, lottery tickets or casino gaming chips prepaid-activation-or-load = The purpose of the transaction is to activate or load a prepaid card</summary>
    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }
}
