using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SubscriptionApiService.Subscriptions.Domain.Model.Commands;
using SubscriptionApiService.Subscriptions.Domain.Services.Commands;
using SubscriptionApiService.Subscriptions.Infrastructure.Messaging.Events;

namespace SubscriptionApiService.Subscriptions.Infrastructure.Messaging.RabbitMQ;

public class UserRegisteredConsumer(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration
) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var rabbitUri = configuration["RabbitMQ:Uri"];

        if (string.IsNullOrWhiteSpace(rabbitUri))
            throw new InvalidOperationException(
                "RabbitMQ:Uri is not configured."
            );

        var factory = new ConnectionFactory
        {
            Uri = new Uri(rabbitUri)
        };

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken
            );

        await channel.QueueDeclareAsync(
            queue: "user.registered",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, args) =>
        {
            try
            {
                var message =
                    JsonSerializer.Deserialize<UserRegisteredEvent>(
                        args.Body.ToArray()
                    );

                if (message is null)
                    throw new InvalidOperationException(
                        "Invalid UserRegisteredEvent"
                    );

                await using var scope =
                    scopeFactory.CreateAsyncScope();

                var commandService = scope.ServiceProvider
                    .GetRequiredService<ISubscriptionCommandService>();

                var command = new CreateSubscriptionCommand(
                    message.UserId,
                    null,
                    null,
                    null,
                    null
                );

                await commandService.Handle(command);

                await channel.BasicAckAsync(
                    args.DeliveryTag,
                    multiple: false
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error processing message: {ex}"
                );

                await channel.BasicNackAsync(
                    args.DeliveryTag,
                    multiple: false,
                    requeue: true
                );
            }
        };

        await channel.BasicConsumeAsync(
            queue: "user.registered",
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        await Task.Delay(
            Timeout.InfiniteTimeSpan,
            stoppingToken
        );
    }
}