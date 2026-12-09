using CarDealershipApi.Models;

namespace CarDealershipApi.Events;

public static class CarEventTypes
{
    public const string Create = "CREATE";
    public const string Update = "UPDATE";
    public const string Delete = "DELETE";
}

public class CarEvent
{
    public string EventType { get; set; } = string.Empty;
    public Car Car { get; set; } = null!;
}