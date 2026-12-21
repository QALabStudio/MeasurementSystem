using MeasurementSystem.Api.Modules.IndoorTemperatureModule.Models;

namespace MeasurementSystem.Api.Modules.IndoorTemperatureModule.Repositories;

public class IndoorTemperatureRepository : IIndoorTemperatureRepository
{
    private IndoorTemperatureMeasurement? _latest;

    private readonly object _lock = new();

    public void Save(IndoorTemperatureMeasurement measurement)
    {
        lock (_lock)
        {
            if (_latest is null || measurement.Timestamp >= _latest.Timestamp)
            {
                _latest = measurement;
            }
        }
    }

    public IndoorTemperatureMeasurement? GetLatest()
    {
        lock (_lock)
        {
            return _latest;
        }
    }
}