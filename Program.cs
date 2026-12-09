using CarDealershipApi.Events;
using CarDealershipApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Репозитории
builder.Services.AddSingleton<ICarRepository>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var inner = new CarRepository(cfg);
    var publisher = sp.GetRequiredService<IEventPublisher>();
    var logger = sp.GetRequiredService<ILogger<EventPublishingCarRepository>>();
    return new EventPublishingCarRepository(inner, publisher, logger);
});

builder.Services.AddSingleton<IDealerRepository, DealerRepository>();

// RabbitMQ — синглтон, подключается лениво
builder.Services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();

var app = builder.Build();

// Swagger — включаем в Development (в контейнере ASPNETCORE_ENVIRONMENT=Development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

// Не используем UseHttpsRedirection() в контейнере — иначе редирект на https, которого нет
app.Run();