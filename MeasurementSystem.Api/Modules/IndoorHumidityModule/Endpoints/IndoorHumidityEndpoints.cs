using MeasurementSystem.Api.Modules.IndoorHumidityModule.Models;
using MeasurementSystem.Api.Modules.IndoorHumidityModule.Services;

namespace MeasurementSystem.Api.Modules.IndoorHumidityModule.Endpoints;

public static class IndoorHumidityEndpoints
{
    public static IEndpointRouteBuilder MapIndoorHumidityEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/humidity");

        group.MapPost("", PostMeasurement);
        group.MapGet("", GetLatestMeasurement);

        return endpoints;
    }

    private static IResult PostMeasurement(
        IndoorHumidityMeasurement measurement,
        IIndoorHumidityService service)
    {
        try
        {
            service.Save(measurement);
            return Results.Ok();
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    private static IResult GetLatestMeasurement(
        IIndoorHumidityService service)
    {
        var latest = service.GetLatest();

        return latest is null
            ? Results.NotFound()
            : Results.Ok(latest);
    }
}