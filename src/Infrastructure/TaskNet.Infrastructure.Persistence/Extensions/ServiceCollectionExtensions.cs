using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskNet.Application.Abstractions.Repositories;
using TaskNet.Infrastructure.Persistence.PersistenceDb;
using TaskNet.Infrastructure.Persistence.Repositories;
using TaskNet.Shared.Kernel.Time;

namespace TaskNet.Infrastructure.Persistence.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration config, string? connectionName = "AppConnection")
    {
        var conn = config.GetConnectionString(connectionName ?? "AppConnection")
                  ?? throw new InvalidOperationException("Connection string not found.");

        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseNpgsql(conn, npg => npg.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));
        });

        // Clock Real
        services.AddSingleton<IClock, SystemClock>();

        // Repos/UnitOfWork
        services.AddScoped(typeof(IReadRepository<,>), typeof(EfReadRepository<,>));
        services.AddScoped(typeof(IRepository<,>), typeof(EfRepository<,>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
