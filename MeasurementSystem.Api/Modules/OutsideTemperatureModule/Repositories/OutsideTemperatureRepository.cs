using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Models;

namespace MeasurementSystem.Api.Modules.OutsideTemperatureModule.Repositories;

public class OutsideTemperatureRepository : IOutsideTemperatureRepository
{
    private OutsideTemperatureMeasurement? _latest;

    private readonly object _lock = new();

    public void Save(OutsideTemperatureMeasurement measurement)
    {
        lock (_lock)
        {
            if (_latest is null || measurement.Timestamp >= _latest.Timestamp)
            {
                _latest = measurement;
            }
        }
    }

    public OutsideTemperatureMeasurement? GetLatest()
    {
        lock (_lock)
        {
            return _latest;
        }
    }
}
