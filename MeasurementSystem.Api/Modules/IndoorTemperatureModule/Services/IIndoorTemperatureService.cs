using MeasurementSystem.Api.Modules.IndoorTemperatureModule.Models;

namespace MeasurementSystem.Api.Modules.IndoorTemperatureModule.Services;

public interface IIndoorTemperatureService
{
    bool PostMeasurement(IndoorTemperature measurement);

    IndoorTemperatureResponse? GetLatestMeasurement();
}