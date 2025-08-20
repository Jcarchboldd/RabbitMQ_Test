namespace Producer.API.Events;

using RabbitMQ.Client;
using System.Text;

public class Send : ISend
{
    private readonly ConnectionFactory factory;
    private readonly ILogger<Send> logger;

    public Send(ILogger<Send> _logger)
    {
        factory = new ConnectionFactory { HostName = "localhost" };
        logger = _logger;
    }

    public async Task SendMessage()
    {
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(queue: "hello", durable: false, exclusive: false, autoDelete: false, arguments: null);

        const string message = "Hello World!";
        var body = Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "hello", body: body);
        logger.LogInformation($"Sent {message}");

    } 
}

