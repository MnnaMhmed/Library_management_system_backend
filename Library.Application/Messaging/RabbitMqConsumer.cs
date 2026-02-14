//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using RabbitMQ.Client.Events;
//using RabbitMQ.Client;
//using Library.Application.Interfaces;
//using Library.Application.DTOs;
//using System.Text;            // علشان Encoding.UTF8
//using System.Text.Json;       // علشان JsonSerializer
//using Microsoft.AspNetCore.SignalR; // لو هتستخدم SignalR
//using Microsoft.Extensions.DependencyInjection; // علشان IServiceScopeFactory
//using Microsoft.Extensions.Hosting; // علشان BackgroundService
//using Library.Infrastructure.Hubs;
//public class RabbitMqConsumer : BackgroundService
//{
//    private readonly IServiceScopeFactory _scopeFactory;

//    public RabbitMqConsumer(IServiceScopeFactory scopeFactory)
//    {
//        _scopeFactory = scopeFactory;
//    }

//    protected override Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        var factory = new ConnectionFactory() { HostName = "localhost" };
//        var connection = factory.CreateConnection();
//        var channel = connection.CreateModel();
//        channel.QueueDeclare(queue: "borrow_requests", durable: false, exclusive: false, autoDelete: false);

//        var consumer = new EventingBasicConsumer(channel);
//        consumer.Received += async (model, ea) =>
//        {
//            using var scope = _scopeFactory.CreateScope();
//            var borrowRepo = scope.ServiceProvider.GetRequiredService<IBorrowRequestRepository>();
//            var hubContext = scope.ServiceProvider.GetRequiredService<NotificationHub>();

//            var body = ea.Body.ToArray();
//            var message = Encoding.UTF8.GetString(body);
//            var dto = JsonSerializer.Deserialize<BorrowRequestDto>(message);

//            if (dto != null)
//            {
//                await borrowRepo.CreateRequestAsync(dto);
//                await hubContext.Clients.Group("Admins")
//                    .SendAsync("ReceiveNotification", $"New borrow request from {dto.username}");
//            }
//        };

//        channel.BasicConsume(queue: "borrow_requests", autoAck: true, consumer: consumer);
//        return Task.CompletedTask;
//    }
//}
