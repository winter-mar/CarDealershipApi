using CarDealershipApi.DTOs;
using CarDealershipApi.Events;
using CarDealershipApi.Models;

namespace CarDealershipApi.Repositories;

public class EventPublishingCarRepository : ICarRepository
{
    private readonly ICarRepository _inner;
    private readonly IEventPublisher _publisher;
    private readonly ILogger<EventPublishingCarRepository> _logger;

    public EventPublishingCarRepository(ICarRepository inner,
                                        IEventPublisher publisher,
                                        ILogger<EventPublishingCarRepository> logger)
    {
        _inner = inner;
        _publisher = publisher;
        _logger = logger;
    }

    public IEnumerable<Car> GetAll() => _inner.GetAll();
    public Car? GetById(int id) => _inner.GetById(id);
    public bool DealerExists(int dealerId) => _inner.DealerExists(dealerId);

    public Car Create(CarInput input)
    {
        var created = _inner.Create(input);
        PublishSafe(CarEventTypes.Create, created);
        return created;
    }

    public Car? Update(int id, CarInput input)
    {
        var updated = _inner.Update(id, input);
        if (updated is not null) PublishSafe(CarEventTypes.Update, updated);
        return updated;
    }

    public bool Delete(int id)
    {
        var existing = _inner.GetById(id);
        if (existing is null) return _inner.Delete(id);

        var ok = _inner.Delete(id);
        if (ok) PublishSafe(CarEventTypes.Delete, existing);
        return ok;
    }

    // Публикуем в фоне, не блокируя HTTP-поток и не роняя запрос при недоступном RabbitMQ
    private void PublishSafe(string eventType, Car car)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await _publisher.PublishAsync(eventType, car);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to publish {EventType} event for car id={CarId}",
                    eventType, car.Id);
            }
        });
    }
}