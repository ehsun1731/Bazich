using BGame.Infrastructure.Messaging.Messages;
using MassTransit;

namespace BGame.RestApi.BackgroundJobs;

public class AuthCleanupScheduler : BackgroundService
{
    private readonly IPublishEndpoint _publish;

    public AuthCleanupScheduler(IPublishEndpoint publish)
    {
        _publish = publish;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);

            await _publish.Publish(new AuthCleanupMessage());
        }
    }
}