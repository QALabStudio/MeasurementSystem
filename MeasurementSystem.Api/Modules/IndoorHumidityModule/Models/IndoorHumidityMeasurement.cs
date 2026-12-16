using System.ComponentModel.DataAnnotations;

namespace MeasurementSystem.Api.Modules.IndoorHumidityModule.Models;

public class IndoorHumidityMeasurement
{
    [Required(ErrorMessage = "DeviceId is required.")]
    [StringLength(64, ErrorMessage = "DeviceId must be at most 64 characters.")]
    public string DeviceId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Type is required.")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Value is required.")]
    [Range(0, 100, ErrorMessage = "Humidity must be between 0 and 100.")]
    public required decimal Value { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    [RegularExpression("^%$", ErrorMessage = "Unit must be '%'.")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timestamp is required.")]
    public string Timestamp { get; set; } = string.Empty;
}   