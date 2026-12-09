using System.Text;
using System.Text.Json;
using CarDealershipApi.Models;
using RabbitMQ.Client;

namespace CarDealershipApi.Events;

public class RabbitMqEventPublisher : IEventPublisher, IAsyncDisposable
{
    private readonly string _host;
    private readonly string _user;
    private readonly string _pass;
    private readonly string _exchange;
    private readonly string _queue;
    private readonly ILogger<RabbitMqEventPublisher> _logger;

    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;
    private IChannel? _channel;
    private bool _initialized;

    public RabbitMqEventPublisher(IConfiguration configuration,
                                  ILogger<RabbitMqEventPublisher> logger)
    {
        _logger = logger;
        var section = configuration.GetSection("RabbitMq");
        _host = section["HostName"] ?? "rabbitmq";
        _user = section["UserName"] ?? "guest";
        _pass = section["Password"] ?? "guest";
        _exchange = section["ExchangeName"] ?? "cars_events_exchange";
        _queue = section["QueueName"] ?? "cars_events_queue";
    }

    private async Task EnsureInitializedAsync(CancellationToken ct)
    {
        if (_initialized) return;

        await _lock.WaitAsync(ct);
        try
        {
            if (_initialized) return;

            var factory = new ConnectionFactory
            {
                HostName = _host,
                UserName = _user,
                Password = _pass
            };

            _connection = await factory.CreateConnectionAsync(ct);
            _channel = await _connection.CreateChannelAsync(cancellationToken: ct);

            await _channel.ExchangeDeclareAsync(
                exchange: _exchange, type: ExchangeType.Fanout,
                durable: true, autoDelete: false, cancellationToken: ct);

            await _channel.QueueDeclareAsync(
                queue: _queue, durable: true, exclusive: false, autoDelete: false,
                cancellationToken: ct);

            await _channel.QueueBindAsync(
                queue: _queue, exchange: _exchange, routingKey: "",
                cancellationToken: ct);

            _initialized = true;
            _logger.LogInformation("RabbitMQ connection initialized ({Host})", _host);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task PublishAsync(string eventType, Car car,
                                   CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);

        var payload = new CarEvent { EventType = eventType, Car = car };
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

        await _channel!.BasicPublishAsync(
            exchange: _exchange,
            routingKey: "",
            mandatory: false,
            basicProperties: new BasicProperties(),
            body: body,
            cancellationToken: cancellationToken);

        _logger.LogInformation("Published {EventType} event for car id={CarId}",
            eventType, car.Id);
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_channel is not null) await _channel.CloseAsync();
            if (_connection is not null) await _connection.CloseAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error while closing RabbitMQ connection");
        }
        finally
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}