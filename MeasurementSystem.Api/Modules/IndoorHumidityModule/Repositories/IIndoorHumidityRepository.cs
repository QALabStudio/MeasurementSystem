
using MeasurementSystem.Api.Modules.IndoorHumidityModule.Models;

namespace MeasurementSystem.Api.Modules.IndoorHumidityModule.Repositories;

public interface IIndoorHumidityRepository
{
    void Save(IndoorHumidityMeasurement measurement);
    IndoorHumidityMeasurement? GetLatest(); 
}

