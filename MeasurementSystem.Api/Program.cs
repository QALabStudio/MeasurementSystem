using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Endpoints;
using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Repositories;
using MeasurementSystem.Api.Modules.OutsideTemperatureModule.Services;

using MeasurementSystem.Api.Modules.IndoorHumidityModule.Endpoints;
using MeasurementSystem.Api.Modules.IndoorHumidityModule.Repositories;
using MeasurementSystem.Api.Modules.IndoorHumidityModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();

builder.Services.AddCors(x =>
{
    x.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();

    });
});
builder.Services.AddSingleton<IOutsideTemperatureRepository, OutsideTemperatureRepository>();

builder.Services.AddSingleton<IOutsideTemperatureService, OutsideTemperatureService>();

builder.Services.AddSingleton<IIndoorHumidityRepository, IndoorHumidityRepository>();

builder.Services.AddScoped<IIndoorHumidityService, IndoorHumidityService>();
var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();
app.MapOpenApi();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapOutsideTemperatureEndpoints();
app.MapIndoorHumidityEndpoints();   

app.Run();