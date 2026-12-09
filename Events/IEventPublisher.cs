using CarDealershipApi.Models;

namespace CarDealershipApi.Events;

public interface IEventPublisher
{
    Task PublishAsync(string eventType, Car car, CancellationToken cancellationToken = default);
}