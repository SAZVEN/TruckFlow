using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TruckFlow.Application.Loads;

namespace TruckFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<SearchLoadsService>();

        services.AddValidatorsFromAssemblyContaining<
            SearchLoadsQueryValidator>();

        return services;
    }
}