using Application.Abstraction;
using Application.Abstraction.CQRS;
using Application.DTOs;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddCQRSServices(this IServiceCollection services)
    {
        var assembly = typeof(ICommandHandler<>).Assembly;

        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes => classes.AssignableToAny(
                typeof(ICommandHandler<>),
                typeof(ICommandHandler<,>),
                typeof(IQueryHandler<,>)
            ))
            .AsImplementedInterfaces()
            .AsSelf()
            .WithScopedLifetime()
        );

        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes => classes.AssignableTo(typeof(IValidator<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );

        services.AddScoped<IMediator, Mediator>();

        return services;
    }

    public static IServiceCollection AddMappingServices(this IServiceCollection services)
    {
        services.AddScoped<UserMapper>();

        return services;
    }
}
