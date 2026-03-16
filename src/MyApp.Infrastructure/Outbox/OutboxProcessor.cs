using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Outbox;

public sealed class OutboxProcessor(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessor> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await ProcessPendingMessagesAsync(ct);
            await Task.Delay(Interval, ct);
        }
    }

    private async Task ProcessPendingMessagesAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db       = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var messages = await db.OutboxMessages
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.OccurredAt)
            .Take(20)
            .ToListAsync(ct);

        if (messages.Count == 0) return;

        foreach (var message in messages)
        {
            var @event = message.Deserialize();
            if (@event is null)
            {
                logger.LogWarning("Could not deserialize outbox message {Id} of type {Type}", message.Id, message.Type);
                message.MarkProcessed(); // descarta mensagem inválida
                continue;
            }

            await mediator.Publish(@event, ct);
            message.MarkProcessed();
        }

        // Salva apenas o ProcessedAt — não gera novos domain events, não cria novos outbox messages
        await db.SaveChangesAsync(ct);
    }
}
