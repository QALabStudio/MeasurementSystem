using System.ComponentModel.DataAnnotations;

namespace MeasurementSystem.Api.Modules.OutsideTemperatureModule.Models;

public class OutsideTemperature
{
    [Required(ErrorMessage = "DeviceId is required.")]
    [StringLength(64, ErrorMessage = "DeviceId must be at most {1} characters.")]
    public string DeviceId { get; set; } = string.Empty;

    [RegularExpression("temperature", ErrorMessage = "Type must be 'temperature'.")]
    public string? Type { get; set; }

    [StringLength(100, ErrorMessage = "Location must be at most {1} characters.")]
    public string? Location { get; set; }

    [Required(ErrorMessage = "Value is required.")]
    public decimal? Value { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    [RegularExpression("°C", ErrorMessage = "Unit must be '°C'.")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timestamp is required.")]
    public string? Timestamp { get; set; }
}