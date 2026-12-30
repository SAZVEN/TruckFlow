using System.ComponentModel.DataAnnotations;

namespace TruckFlow.Api.Configuration;

public sealed class RequestLoggingOptions
{
    public const string SectionName = "RequestLogging";

    [Range(1, 60000)]
    public int SlowRequestThresholdMs { get; init; } = 1000;

    public bool LoggingEnabled { get; init; } = true;
}