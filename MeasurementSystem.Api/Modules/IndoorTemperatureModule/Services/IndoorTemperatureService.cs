using MeasurementSystem.Api.Modules.IndoorTemperatureModule.Models;
using MeasurementSystem.Api.Modules.IndoorTemperatureModule.Repositories;
using System;
using System.Globalization;

namespace MeasurementSystem.Api.Modules.IndoorTemperatureModule.Services;

public class IndoorTemperatureService : IIndoorTemperatureService
{
    private readonly IIndoorTemperatureRepository _repository;

    public IndoorTemperatureService(IIndoorTemperatureRepository repository)
    {
        _repository = repository;
    }

    public bool PostMeasurement(IndoorTemperature measurement)
    {
        if (!TryParseTimestamp(measurement.Timestamp, out var timestamp))
        {
            return false;
        }

        var storedMeasurement = new IndoorTemperatureMeasurement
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

    public IndoorTemperatureResponse? GetLatestMeasurement()
    {
        var measurement = _repository.GetLatest();

        if (measurement is null)
        {
            return null;
        }

        return new IndoorTemperatureResponse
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