using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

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

var consumer = new EventingBasicConsumer(channel);

consumer.Received += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);

    Console.WriteLine("Nhan du lieu:");
    Console.WriteLine(message);
    Console.WriteLine("----------------------");

    channel.BasicAck(ea.DeliveryTag, false);
};

channel.BasicConsume(
    queue: "sensor-readings",
    autoAck: false,
    consumer: consumer
);

Console.WriteLine("MonitorWorker dang cho du lieu...");
Console.WriteLine("Nhan Enter de thoat.");

Console.ReadLine();