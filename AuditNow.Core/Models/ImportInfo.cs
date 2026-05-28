using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ImportInfo
{
    [Key]
    public int ImportID { get; set; }
    public int? AuditGroupID { get; set; }
    [MaxLength(200)]
    public string? FlightID { get; set; }
    public DateTime? FlightDate { get; set; }
    [MaxLength(200)]
    public string? FlightNumber { get; set; }
    [MaxLength(200)]
    public string? FlightType { get; set; }
    public DateTime? OnChocks { get; set; }
    public DateTime? OffChocks { get; set; }
    [MaxLength(200)]
    public string? FlightOrigin { get; set; }
    [MaxLength(200)]
    public string? AircraftRegistration { get; set; }
    [MaxLength(200)]
    public string? AircraftType { get; set; }
    public DateTime? STD { get; set; }
    public DateTime? ATD { get; set; }
    public DateTime? ETD { get; set; }
    public DateTime? ATA { get; set; }
    public DateTime? ETA { get; set; }
    public DateTime? STA { get; set; }
    [MaxLength(200)]
    public string? FlightStand { get; set; }
    [MaxLength(200)]
    public string? BaggageReclaimCarID { get; set; }
    [MaxLength(200)]
    public string? CarrierName { get; set; }
    [MaxLength(200)]
    public string? CodeShareFlights { get; set; }
    [MaxLength(200)]
    public string? DestinationAirportPublicLocationName { get; set; }
    [MaxLength(200)]
    public string? DestinationAirportIATALocationCode { get; set; }
    [MaxLength(200)]
    public string? FlightExceptionCode { get; set; }
    [MaxLength(200)]
    public string? FlightQualifierCode { get; set; }
    [MaxLength(200)]
    public string? FlightStatusCode { get; set; }
    [MaxLength(200)]
    public string? Handler_Baggage { get; set; }
    [MaxLength(200)]
    public string? Handler_Cargo_Ramp { get; set; }
    [MaxLength(200)]
    public string? Handler_Cargo_Doc { get; set; }
    [MaxLength(200)]
    public string? Handler_Catering { get; set; }
    [MaxLength(200)]
    public string? Handler_CheckIn { get; set; }
    [MaxLength(200)]
    public string? Handler_Cleaning { get; set; }
    [MaxLength(200)]
    public string? Handler_Crew_Bus { get; set; }
    [MaxLength(200)]
    public string? Handler_Pax { get; set; }
    [MaxLength(200)]
    public string? Handler_Ramp { get; set; }
    [MaxLength(200)]
    public string? HostAirportLocationICAO { get; set; }
    [MaxLength(200)]
    public string? OriginAirportICAOLocationCode { get; set; }
    [MaxLength(200)]
    public string? FlightNatureCode { get; set; }
    [MaxLength(200)]
    public string? LegType { get; set; }
    [MaxLength(200)]
    public string? MailLoad { get; set; }
    [MaxLength(200)]
    public string? CarrierCode { get; set; }
    [MaxLength(200)]
    public string? Gate { get; set; }
    [MaxLength(200)]
    public string? CargoLoad { get; set; }
    [MaxLength(200)]
    public string? AODBUniqueID { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(20)]
    public string? UpdatedBy { get; set; }
    public bool? Active { get; set; }
}
 