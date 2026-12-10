using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Models;
using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Services;

namespace MeasurementSystem.Api.Modules.OutsideTemperatureModule.Endpoints;

public static class OutsideTemperatureEndpoints
{
    public static IEndpointRouteBuilder MapOutsideTemperatureEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/outside/temperature");

        group.MapPost("", PostMeasurement);

        group.MapGet("", GetLatestMeasurement);

        return endpoints;
    }

    private static IResult PostMeasurement(
        OutsideTemperature measurement,
        IOutsideTemperatureService service)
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
        IOutsideTemperatureService service)
    {
        var measurement = service.GetLatestMeasurement();

        if (measurement is null)
        {
            return Results.NotFound(new
            {
                code = "no_measurement",
                message = "No outside temperature measurement available."
            });
        }

        return Results.Ok(measurement);
    }
}