using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using FluentValidation;
using StepCalc.Api.Data;
using StepCalc.Api.Features.Calculate.Services;
using StepCalc.Api.Features.Profiles.ApiModels;
using StepCalc.Api.Features.Profiles.Repositories;
using StepCalc.Api.Features.WalkingPad;
using StepCalc.Api.Features.WalkingPad.Workouts.Repositories;
using StepCalc.Api.Options;
using StepCalc.Api.Runtime;
using StepCalc.Client.Abstractions;
using StepCalc.Client.Models;
using StepCalc.Client.Services;
using StepCalc.Protocol.Parsing;
using StepCalc.WindowsBle.Abstractions;
using StepCalc.WindowsBle.Gatt;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<IDbConnectionFactory, SqlServerDbConnectionFactory>();

builder.Services.Configure<WalkingPadOptions>(
    builder.Configuration.GetSection("WalkingPad"));

builder.Services.AddSingleton<IBleDeviceClient, WindowsBleDeviceClient>();

builder.Services.AddSingleton<IWalkingPadPacketParser, WalkingPadPacketParser>();

builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<
        IOptions<WalkingPadOptions>>().Value;

    return new WalkingPadClientOptions
    {
        PollingInterval = TimeSpan.FromMilliseconds(
            options.PollingIntervalMilliseconds)
    };
});

builder.Services.AddSingleton<IWalkingPadClient, WalkingPadClient>();

builder.Services.AddSingleton<IWalkingPadRuntime, WalkingPadRuntime>();

builder.Services.AddSingleton<IWalkingPadWorkoutRuntime, WalkingPadWorkoutRuntime>();

builder.Services.AddSingleton<IProfilesRepository, ProfilesRepository>();
builder.Services.AddScoped<IValidator<CreateProfileRequest>, CreateProfileRequestValidator>();
builder.Services.AddSingleton<ICalculateStepsService, CalculateStepsStepsService>();
builder.Services.AddSingleton<IWorkoutsRepository, WorkoutsRepository>();

builder.Services.AddOpenApi();

builder.Services.AddSignalR();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "StepCalc API";
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.MapHub<WalkingPadHub>("/hubs/walkingpad");

app.Run();

