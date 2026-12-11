using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Models;

namespace MeasurementSystem.Api.Modules.OutsideTemperatureModule.Repositories;

public interface IOutsideTemperatureRepository
{
    void Save(OutsideTemperatureMeasurement measurement);

    OutsideTemperatureMeasurement? GetLatest();
}