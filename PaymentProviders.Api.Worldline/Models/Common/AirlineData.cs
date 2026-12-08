using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AirlineData
{
    /// <summary>Numeric code identifying the agent This field is used by the following payment products: 840</summary>
    [JsonProperty("agentNumericCode")]
    public string? AgentNumericCode { get; set; }

    /// <summary>Airline numeric code This field is used by the following payment products: 840</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("flightDate")]
    public string? FlightDate { get; set; }

    /// <summary>Indicator representing the type of flight on the itinerary.</summary>
    [JsonProperty("flightIndicator")]
    public string? FlightIndicator { get; set; }

    /// <summary>Object that holds the data on the individual legs of the flight ticket</summary>
    [JsonProperty("flightLegs")]
    public List<AirlineFlightLeg>? FlightLegs { get; set; }

    /// <summary>Airline tracing number This field is used by the following payment products: cards</summary>
    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    [JsonProperty("isETicket")]
    public bool? IsETicket { get; set; }

    /// <summary>Indicates if the ticket is refundable or not. true - Restricted, the ticket is non-refundable false - No restrictions, the ticket is (partially) refundable This field is used by the following payment products: 840</summary>
    [JsonProperty("isRestrictedTicket")]
    public bool? IsRestrictedTicket { get; set; }

    [JsonProperty("isThirdParty")]
    public bool? IsThirdParty { get; set; }

    /// <summary>This is the date of issue recorded in the airline system In a case of multiple issuances of the same ticket to a cardholder, you should use the last ticket date. Format: YYYYMMDD This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("issueDate")]
    public string? IssueDate { get; set; }

    /// <summary>Your ID of the customer in the context of the airline data This field is used by the following payment products: 840</summary>
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("passengerName")]
    public string? PassengerName { get; set; }

    /// <summary>Object that holds the data on the individual passengers This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("passengers")]
    public List<AirlinePassenger>? Passengers { get; set; }

    [JsonProperty("placeOfIssue")]
    public string? PlaceOfIssue { get; set; }

    [JsonProperty("pnr")]
    public string? Pnr { get; set; }

    /// <summary>IATA point of sale name This field is used by the following payment products: 840</summary>
    [JsonProperty("pointOfSale")]
    public string? PointOfSale { get; set; }

    [JsonProperty("posCityCode")]
    public string? PosCityCode { get; set; }

    /// <summary>Three-letter ISO currency code representing the currency in which ticket purchase amount is expressed.</summary>
    [JsonProperty("ticketCurrency")]
    public string? TicketCurrency { get; set; }

    [JsonProperty("ticketDeliveryMethod")]
    public string? TicketDeliveryMethod { get; set; }

    /// <summary>The ticket or document number contains: Airline code: 3-digit airline code number Form code: A maximum of 3 digits indicating the type of document, the source of issue and the number of coupons it contains Serial number: A maximum of 8 digits allocated on a sequential basis, provided that the total number of digits allocated to the form code and serial number shall not exceed ten TICKETNUMBER can be replaced with PNR if the ticket number is unavailable This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("ticketNumber")]
    public string? TicketNumber { get; set; }

    /// <summary>Total fare for all legs on the ticket, excluding taxes and fees. If multiple tickets are purchased, this is the total fare for all tickets This field is used by the following payment products: 840</summary>
    [JsonProperty("totalFare")]
    public long? TotalFare { get; set; }

    /// <summary>Total fee for all legs on the ticket. If multiple tickets are purchased, this is the total fee for all tickets This field is used by the following payment products: 840</summary>
    [JsonProperty("totalFee")]
    public long? TotalFee { get; set; }

    /// <summary>Total taxes for all legs on the ticket. If multiple tickets are purchased, this is the total taxes for all tickets This field is used by the following payment products: 840</summary>
    [JsonProperty("totalTaxes")]
    public long? TotalTaxes { get; set; }

    /// <summary>Name of the travel agency issuing the ticket. For direct airline integration, leave this property blank This field is used by the following payment products: 840</summary>
    [JsonProperty("travelAgencyName")]
    public string? TravelAgencyName { get; set; }
}
