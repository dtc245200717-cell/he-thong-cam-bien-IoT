using IoTData;
using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;

namespace NotificationService.Services;

public class AlertConsumerService : BackgroundService
{
    private readonly IHubContext<AlertHub> hub;

    public AlertConsumerService(IHubContext<AlertHub> hub)
    {
        this.hub = hub;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            DispatchConsumersAsync = true
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "sensor-alerts",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        channel.BasicQos(0, 1, false);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.Received += async (model, ea) =>
        {
            SensorAlert? alert;

            try
            {
                alert = JsonSerializer.Deserialize<SensorAlert>(
                    ea.Body.ToArray());

                if (alert == null)
                    throw new JsonException("Du lieu rong");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                channel.BasicReject(ea.DeliveryTag, false);
                return;
            }

            try
            {
                await hub.Clients.All.SendAsync(
                    "ReceiveAlert",
                    alert,
                    stoppingToken
                );

                channel.BasicAck(ea.DeliveryTag, false);

                Console.WriteLine(
                    $"Da gui canh bao cam bien {alert.SensorId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                channel.BasicNack(
                    ea.DeliveryTag,
                    false,
                    true
                );
            }
        };

        channel.BasicConsume(
            queue: "sensor-alerts",
            autoAck: false,
            consumer: consumer
        );

        Console.WriteLine("NotificationService dang chay...");

        try
        {
            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}