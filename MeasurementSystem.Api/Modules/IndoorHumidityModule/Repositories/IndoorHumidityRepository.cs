using MeasurementSystem.Api.Modules.IndoorHumidityModule.Models;

namespace MeasurementSystem.Api.Modules.IndoorHumidityModule.Repositories;

public class IndoorHumidityRepository : IIndoorHumidityRepository
{
    private IndoorHumidityMeasurement? _latestMeasurement;

    public void Save(IndoorHumidityMeasurement measurement)
    {
        _latestMeasurement = measurement;   
    }

    public IndoorHumidityMeasurement? GetLatest()
    {
        return _latestMeasurement;
    }
}   