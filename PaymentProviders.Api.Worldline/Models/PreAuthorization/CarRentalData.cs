using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CarRentalData
{
    /// <summary>This field contains the Auto Rental Agreement/Invoice Number (a.k.a., contract number) that corresponds to the rental agreement issued by the auto rental agency and signed by the cardholder. Amex =&amp;lt; an1-20 characters MasterCard =&amp;lt; an1-9 characters Visa =&amp;lt; an25 characters</summary>
    [JsonProperty("agreementNumber")]
    public string? AgreementNumber { get; set; }

    /// <summary>Cardholder has been notified of charge?</summary>
    [JsonProperty("cardholderNotified")]
    public bool? CardholderNotified { get; set; }

    /// <summary>Fare amount (must be using currency of the transaction)</summary>
    [JsonProperty("chargesAmount")]
    public long? ChargesAmount { get; set; }

    /// <summary>Indicates type of additional charges added to an cardholder’s bill after return.</summary>
    [JsonProperty("chargesCategory")]
    public string? ChargesCategory { get; set; }

    /// <summary>This field contains a value that corresponds to the distance traveled during the rental period. Amex =&amp;lt; n1-5 MasterCard =&amp;lt; n1-4 Visa =&amp;lt; n1-5</summary>
    [JsonProperty("distanceMeasure")]
    public long? DistanceMeasure { get; set; }

    /// <summary>This field contains a code that corresponds to the unit of measure applicable to the distance traveled.</summary>
    [JsonProperty("distanceUnit")]
    public string? DistanceUnit { get; set; }

    /// <summary>Unique identifier of the driver</summary>
    [JsonProperty("driverIdentificationNumber")]
    public string? DriverIdentificationNumber { get; set; }

    /// <summary>This field contains the driver's Tax Identification Number (Tax ID). Amex =&amp;lt; an1-20 Visa =&amp;lt; an1-20</summary>
    [JsonProperty("driverTaxNumber")]
    public string? DriverTaxNumber { get; set; }

    /// <summary>Object containing specific data regarding the pickup or return of a rental car</summary>
    [JsonProperty("pickupDetails")]
    public CarRentalPickupReturnData? PickupDetails { get; set; }

    /// <summary>Fare amount.</summary>
    [JsonProperty("rentalRateAmount")]
    public long? RentalRateAmount { get; set; }

    /// <summary>Indicates daily, weekly or monthly rental rate</summary>
    [JsonProperty("rentalRateType")]
    public string? RentalRateType { get; set; }

    /// <summary>This field contains the name of the person or business entity charged for the reservation or vehicle rental.</summary>
    [JsonProperty("renterName")]
    public string? RenterName { get; set; }

    /// <summary>Object containing specific data regarding the pickup or return of a rental car</summary>
    [JsonProperty("returnDetails")]
    public CarRentalPickupReturnData? ReturnDetails { get; set; }

    /// <summary>This field indicate the taxable status (taxable/tax exempt).</summary>
    [JsonProperty("taxExemptIndicator")]
    public bool? TaxExemptIndicator { get; set; }

    /// <summary>Customer service toll free number.</summary>
    [JsonProperty("tollFreeNumber")]
    public string? TollFreeNumber { get; set; }

    /// <summary>Object containing specific data regarding the vehicle</summary>
    [JsonProperty("vehicle")]
    public CarRentalVehicleData? Vehicle { get; set; }
}
