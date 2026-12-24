using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AirlineFlightLeg
{
    /// <summary>Reservation Booking Designator This field is used by the following payment products: cards</summary>
    [JsonProperty("airlineClass")]
    public string? AirlineClass { get; set; }

    /// <summary>Arrival airport/city code This field is used by the following payment products: 840</summary>
    [JsonProperty("arrivalAirport")]
    public string? ArrivalAirport { get; set; }

    /// <summary>The arrival time in the local time zone Format: HH:MM This field is used by the following payment products: 840</summary>
    [JsonProperty("arrivalTime")]
    public string? ArrivalTime { get; set; }

    /// <summary>IATA carrier code This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("carrierCode")]
    public string? CarrierCode { get; set; }

    /// <summary>Identifying number of a ticket issued to a passenger in conjunction with this ticket and that constitutes a single contract of carriage This field is used by the following payment products: 840</summary>
    [JsonProperty("conjunctionTicket")]
    public string? ConjunctionTicket { get; set; }

    /// <summary>The coupon number associated with this leg of the trip. A ticket can contain several legs of travel, and each leg of travel requires a separate coupon This field is used by the following payment products: 840</summary>
    [JsonProperty("couponNumber")]
    public string? CouponNumber { get; set; }

    /// <summary>Date of the leg Format: YYYYMMDD This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>The departure time in the local time at the departure airport Format: HH:MM This field is used by the following payment products: 840</summary>
    [JsonProperty("departureTime")]
    public string? DepartureTime { get; set; }

    /// <summary>An endorsement can be an agency-added notation or a mandatory government required notation, such as value-added tax. A restriction is a limitation based on the type of fare, such as a ticket with a 3-day minimum stay This field is used by the following payment products: 840</summary>
    [JsonProperty("endorsementOrRestriction")]
    public string? EndorsementOrRestriction { get; set; }

    /// <summary>New ticket number that is issued when a ticket is exchanged This field is used by the following payment products: 840</summary>
    [JsonProperty("exchangeTicket")]
    public string? ExchangeTicket { get; set; }

    [JsonProperty("fare")]
    public string? Fare { get; set; }

    /// <summary>Fare Basis/Ticket Designator This field is used by the following payment products: 840</summary>
    [JsonProperty("fareBasis")]
    public string? FareBasis { get; set; }

    /// <summary>Fee for this leg of the trip This field is used by the following payment products: 840</summary>
    [JsonProperty("fee")]
    public long? Fee { get; set; }

    /// <summary>The flight number of the current leg. This field is used by the following payment products: 840</summary>
    [JsonProperty("flightCode")]
    public string? FlightCode { get; set; }

    /// <summary>The flight number assigned by the airline carrier with no leading spaces Should be a numeric string This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("flightNumber")]
    public string? FlightNumber { get; set; }

    /// <summary>Fee for this leg of the trip This field is used by the following payment products: 840</summary>
    [JsonProperty("legFare")]
    public long? LegFare { get; set; }

    [JsonProperty("number")]
    public long? Number { get; set; }

    /// <summary>Origin airport/city code This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("originAirport")]
    public string? OriginAirport { get; set; }

    /// <summary>PassengerClass if this leg This field is used by the following payment products: 840</summary>
    [JsonProperty("passengerClass")]
    public string? PassengerClass { get; set; }

    /// <summary>Possible values are: permitted = Stopover permitted non-permitted = Stopover not permitted This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("stopoverCode")]
    public string? StopoverCode { get; set; }

    /// <summary>Taxes for this leg of the trip This field is used by the following payment products: 840</summary>
    [JsonProperty("taxes")]
    public long? Taxes { get; set; }
}
