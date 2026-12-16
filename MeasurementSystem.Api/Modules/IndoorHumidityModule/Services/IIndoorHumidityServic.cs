using MeasurementSystem.Api.Modules.IndoorHumidityModule.Models;

namespace MeasurementSystem.Api.Modules.IndoorHumidityModule.Services;

public interface IIndoorHumidityService
{
    void Save(IndoorHumidityMeasurement measurement);

    IndoorHumidityMeasurement? GetLatest();
}

