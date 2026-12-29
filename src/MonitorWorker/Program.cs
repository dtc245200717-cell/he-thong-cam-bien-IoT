
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;
using IoTData;

Database.Initialize();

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

channel.BasicQos(0, 1, false);

using var alertPublisher = new AlertPublisher();

var consumer = new EventingBasicConsumer(channel);

consumer.Received += (model, ea) =>
{
    ReadingMessage? message;

    try
    {
        message = JsonSerializer
            .Deserialize<ReadingMessage>(ea.Body.Span);

        if (message == null
            || message.MessageId == Guid.Empty
            || message.SensorId <= 0
            || !double.IsFinite(message.Value)
            || !double.IsFinite(message.Threshold))
        {
            throw new JsonException(
                "Du lieu khong hop le");
        }
    }
    catch (JsonException ex)
    {
        Console.WriteLine(ex.Message);
        channel.BasicReject(ea.DeliveryTag, false);
        return;
    }

    try
    {
        bool isAlert =
            message.Value > message.Threshold;

        bool saved = Database.SaveReading(
            message, isAlert);

        if (saved)
        {
            Console.WriteLine(
                $"Cam bien ID: {message.SensorId}");

            Console.WriteLine(
                $"Gia tri: {message.Value}");

            Console.WriteLine(
                $"Nguong: {message.Threshold}");

            if (isAlert)
            {
                Console.ForegroundColor =
                    ConsoleColor.Red;

                Console.WriteLine(
                    "CANH BAO: Gia tri vuot nguong!");

                var alert = new SensorAlert(
                    message.MessageId,
                    message.SensorId,
                    message.Value,
                    message.Threshold,
                    message.Timestamp,
                    "Gia tri vuot nguong!"
                );

                alertPublisher.Publish(alert);

                Console.WriteLine(
                    "Da gui canh bao vao RabbitMQ");
            }
            else
            {
                Console.ForegroundColor =
                    ConsoleColor.Green;

                Console.WriteLine(
                    "Trang thai: Binh thuong");
            }

            Console.ResetColor();

            Console.WriteLine(
                "Da luu vao Database");

            Console.WriteLine("----------------------");
        }

        channel.BasicAck(ea.DeliveryTag, false);
    }
    catch (Exception ex)
    {
        Console.ResetColor();

        Console.WriteLine(
            $"Loi xu ly: {ex.Message}");

        Thread.Sleep(2000);

        channel.BasicNack(
            ea.DeliveryTag, false, true);
    }
};

channel.BasicConsume(
    queue: "sensor-readings",
    autoAck: false,
    consumer: consumer
);

Console.WriteLine("MonitorWorker dang chay...");
Console.WriteLine("Nhan Enter de thoat.");

Console.ReadLine();
