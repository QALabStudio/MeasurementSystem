using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Models;

namespace MeasurementSystem.Api.Modules.OutsideTemperatureModule.Services;

public interface IOutsideTemperatureService
{
    bool PostMeasurement(OutsideTemperature measurement);

    OutsideTemperatureResponse? GetLatestMeasurement();
}