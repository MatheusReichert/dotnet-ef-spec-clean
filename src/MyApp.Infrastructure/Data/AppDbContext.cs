using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common;
using MyApp.Domain.Entities;
using MyApp.Domain.Events;
using MyApp.Infrastructure.Outbox;

namespace MyApp.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Product> Products => Set<Product>();
    internal DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Coleta e limpa eventos ANTES do save para evitar re-entrada se handlers chamarem SaveChangesAsync
        var events = CollectAndClearEvents();

        // Serializa eventos como OutboxMessages na MESMA unit of work:
        // dado + outbox são gravados atomicamente — eliminando o dual write problem.
        // O OutboxProcessor lê e publica de forma assíncrona e idempotente.
        OutboxMessages.AddRange(events.Select(OutboxMessage.From));

        return await base.SaveChangesAsync(cancellationToken);
    }

    private List<IDomainEvent> CollectAndClearEvents()
    {
        var entities = ChangeTracker.Entries<IHasDomainEvents>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToList();

        var events = entities.SelectMany(e => e.DomainEvents).ToList();

        foreach (var entity in entities)
            entity.ClearDomainEvents();

        return events;
    }
}
