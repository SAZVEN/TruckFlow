using TruckFlow.Api.Configuration;
using TruckFlow.Api.ExceptionHandling;
using TruckFlow.Api.Middlewares;
using TruckFlow.Application;
using TruckFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// MVC and API controllers

builder.Services.AddControllers();

// Authorization

builder.Services.AddAuthorization();

// OpenAPI documentation

builder.Services.AddOpenApi();

// Centralized exception handling

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<
    GlobalExceptionHandler>();

// Application services

builder.Services.AddApplication();

// Infrastructure services

builder.Services.AddInfrastructure(
    builder.Configuration);

// Time provider

builder.Services.AddSingleton<TimeProvider>(
    TimeProvider.System);

// Configuration and options

builder.Services
    .AddOptions<RequestLoggingOptions>()
    .BindConfiguration(RequestLoggingOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

// Request logging and timing

app.UseMiddleware<RequestTimingMiddleware>();

// Global exception handling

app.UseExceptionHandler();

// HTTPS

app.UseHttpsRedirection();

// Development documentation

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "TruckFlow API v1");

        options.RoutePrefix = "swagger";

        options.DocumentTitle = "TruckFlow API";
    });
}

// Routing

app.UseRouting();

// Authentication will be added in the next phase.

// Authorization

app.UseAuthorization();

// API endpoints

app.MapControllers();


app.MapGet("/", () =>
    Results.Redirect("/swagger"));

app.Run();

public partial class Program
{
}