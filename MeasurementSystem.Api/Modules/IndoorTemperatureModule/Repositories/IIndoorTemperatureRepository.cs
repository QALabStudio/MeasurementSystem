using MeasurementSystem.Api.Modules.IndoorTemperatureModule.Models;

namespace MeasurementSystem.Api.Modules.IndoorTemperatureModule.Repositories;

public interface IIndoorTemperatureRepository
{
    void Save(IndoorTemperatureMeasurement measurement);

    IndoorTemperatureMeasurement? GetLatest();
}