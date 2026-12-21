using MeasurementSystem.Api.Modules.IndoorTemperatureModule.Models;
using MeasurementSystem.Api.Modules.IndoorTemperatureModule.Services;

namespace MeasurementSystem.Api.Modules.IndoorTemperatureModule.Endpoints;

public static class IndoorTemperatureEndpoints
{
    public static IEndpointRouteBuilder MapIndoorTemperatureEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/indoor/temperature");

        group.MapPost("", PostMeasurement);

        group.MapGet("", GetLatestMeasurement);

        return endpoints;
    }

    private static IResult PostMeasurement(
        IndoorTemperature measurement,
        IIndoorTemperatureService service)
    {
        if (!service.PostMeasurement(measurement))
        {
            return Results.BadRequest(new
            {
                message = "Timestamp must be a valid date and time with a time zone."
            });
        }

        return Results.Ok();
    }

    private static IResult GetLatestMeasurement(
        IIndoorTemperatureService service)
    {
        var measurement = service.GetLatestMeasurement();

        if (measurement is null)
        {
            return Results.NotFound(new
            {
                code = "no_measurement",
                message = "No indoor temperature measurement available."
            });
        }

        return Results.Ok(measurement);
    }
}