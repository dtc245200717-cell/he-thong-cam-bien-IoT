using IoTData;
using RabbitMQ.Client;
using System.Text.Json;

public sealed class AlertPublisher : IDisposable
{
    private readonly IConnection connection;
    private readonly IModel channel;
    private readonly object sync = new();

    public AlertPublisher()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        connection = factory.CreateConnection();
        channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "sensor-alerts",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        channel.ConfirmSelect();
    }

    public void Publish(SensorAlert alert)
    {
        lock (sync)
        {
            var body = JsonSerializer.SerializeToUtf8Bytes(alert);

            var properties = channel.CreateBasicProperties();

            properties.Persistent = true;
            properties.ContentType = "application/json";

            channel.BasicPublish(
                exchange: "",
                routingKey: "sensor-alerts",
                mandatory: true,
                basicProperties: properties,
                body: body
            );

            channel.WaitForConfirmsOrDie(
                TimeSpan.FromSeconds(5));
        }
    }

    public void Dispose()
    {
        channel.Dispose();
        connection.Dispose();
    }
}