using BGame.Infrastructure.Messaging.Messages;
using BGame.Services.Security.Jobs.Contracts;
using MassTransit;

namespace BGame.Infrastructure.Messaging.Consumers;

public class AuthCleanupConsumer : IConsumer<AuthCleanupMessage>
{
    private readonly AuthCleanupJob _job;

    public AuthCleanupConsumer(AuthCleanupJob job)
    {
        _job = job;
    }

    public async Task Consume(ConsumeContext<AuthCleanupMessage> context)
    {
        await _job.Execute();
    }
}