using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace SensorAPI.Services;

public class RabbitMQService
{
    public void SendMessage(object data)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "sensor-readings",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var json = JsonSerializer.Serialize(data);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        channel.ConfirmSelect();

        channel.BasicPublish(
            exchange: "",
            routingKey: "sensor-readings",
            basicProperties: properties,
            body: body
        );

        channel.WaitForConfirmsOrDie(
            TimeSpan.FromSeconds(5));

        Console.WriteLine("Da gui du lieu vao RabbitMQ");
    }
}