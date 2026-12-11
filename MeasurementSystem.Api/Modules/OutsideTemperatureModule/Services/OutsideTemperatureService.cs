using System.Globalization;
using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Models;
using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Repositories;

namespace MeasurementSystem.Api.Modules.OutsideTemperatureModule.Services;

public class OutsideTemperatureService : IOutsideTemperatureService
{
    private readonly IOutsideTemperatureRepository _repository;

    public OutsideTemperatureService(IOutsideTemperatureRepository repository)
    {
        _repository = repository;
    }

    public bool PostMeasurement(OutsideTemperature measurement)
    {
        if (!TryParseTimestamp(measurement.Timestamp, out var timestamp))
        {
            return false;
        }

        var storedMeasurement = new OutsideTemperatureMeasurement
        {
            DeviceId = measurement.DeviceId,
            Type = measurement.Type,
            Location = measurement.Location,
            Value = measurement.Value!.Value,
            Unit = measurement.Unit,
            Timestamp = timestamp
        };

        _repository.Save(storedMeasurement);

        return true;
    }

    public OutsideTemperatureResponse? GetLatestMeasurement()
    {
        var measurement = _repository.GetLatest();

        if (measurement is null)
        {
            return null;
        }

        return new OutsideTemperatureResponse
        {
            DeviceId = measurement.DeviceId,
            Type = measurement.Type,
            Location = measurement.Location,
            Value = measurement.Value,
            Unit = measurement.Unit,
            Timestamp = measurement.Timestamp
        };
    }

    private static bool TryParseTimestamp(
        string? text, out DateTimeOffset timestamp)
    {
        timestamp = default;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        text = text.Trim();

        if (text.EndsWith("Z", StringComparison.Ordinal))
        {
            text = text[..^1] + "+00:00";
        }

        string[] formats =
        {
            "yyyy-MM-dd HH:mm zzz",
            "yyyy-MM-dd HH:mm:ss zzz",
            "yyyy-MM-dd'T'HH:mmzzz",
            "yyyy-MM-dd'T'HH:mm:sszzz",
            "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFzzz"
        };

        return DateTimeOffset.TryParseExact(
            text,
            formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out timestamp);
    }
}