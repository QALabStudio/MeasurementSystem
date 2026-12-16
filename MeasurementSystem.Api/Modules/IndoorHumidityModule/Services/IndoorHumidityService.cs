
using MeasurementSystem.Api.Modules.IndoorHumidityModule.Models;
using MeasurementSystem.Api.Modules.IndoorHumidityModule.Repositories;

namespace MeasurementSystem.Api.Modules.IndoorHumidityModule.Services;

public class IndoorHumidityService : IIndoorHumidityService
{
    private readonly IIndoorHumidityRepository _repository;

    public IndoorHumidityService(IIndoorHumidityRepository repository)
    {
        _repository = repository;
    }

    public void Save(IndoorHumidityMeasurement measurement)
    {
        if (string.IsNullOrWhiteSpace(measurement.DeviceId))
            throw new ArgumentException("DeviceId cannot be empty.");

        if (measurement.Value < 0 || measurement.Value > 100)
            throw new ArgumentException("Humidity must be between 0 and 100.");

        if (measurement.Unit != "%")
            throw new ArgumentException("Unit must be %.");

        if (measurement.Timestamp == default)
            throw new ArgumentException("Timestamp is required.");

        if (!string.Equals(measurement.Type, "humidity",
        StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Type must be humidity.");

        if (!string.Equals(measurement.Location, "inside",
        StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Location must be inside.");

        _repository.Save(measurement);
    }

    public IndoorHumidityMeasurement? GetLatest()
    {
        return _repository.GetLatest();
    }
}