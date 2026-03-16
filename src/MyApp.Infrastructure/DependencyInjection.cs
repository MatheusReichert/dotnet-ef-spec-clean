using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Common;
using MyApp.Infrastructure.Data;
using MyApp.Infrastructure.Outbox;

namespace MyApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // SQLite in-memory: conexão singleton para que todos os scopes compartilhem o mesmo banco.
        // Se cada DbContext abrisse sua própria conexão ":memory:", cada request teria um banco vazio.
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        services.AddSingleton(connection);

        services.AddDbContext<AppDbContext>((sp, opt) =>
            opt.UseSqlite(sp.GetRequiredService<SqliteConnection>()));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddHostedService<OutboxProcessor>();

        return services;
    }
}
