using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TruckFlow.Application.Common.Exceptions;
using TruckFlow.Domain.Exceptions;

namespace TruckFlow.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler
    : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService)
    {
        _logger = logger;

        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            return false;
        }

        var error = exception switch
        {
            NotFoundException =>
                (404, "Resource not found", "Resource.NotFound"),

            ConflictException conflict =>
                (409, "Resource conflict", conflict.Code),

            RequestValidationException =>
                (400, "Validation failed", "Request.Invalid"),

            DomainException domain =>
                (422, "Business rule violation", domain.Code),

            _ =>
                (500, "Internal server error", "Server.Error")
        };

        var (statusCode, title, code) = error;

        if (statusCode == 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                "Request failed with {Code}. TraceId: {TraceId}",
                code,
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,

            Title = title,

            Detail = statusCode == 500
                ? "An unexpected error occurred."
                : exception.Message,

            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["code"] = code;

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        if (exception is RequestValidationException validation)
        {
            problemDetails.Extensions["errors"] =
                validation.Errors;
        }

        httpContext.Response.StatusCode = statusCode;

        var written = await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,

                ProblemDetails = problemDetails
            });

        if (!written)
        {
            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken: cancellationToken);
        }

        return true;
    }
}