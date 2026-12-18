using Microsoft.AspNetCore.Mvc;
using IoTData;
using SensorAPI.Services;

namespace SensorAPI.Controllers;

[ApiController]
[Route("sensors")]
public class SensorsController : ControllerBase
{
    [HttpPost]
    public IActionResult CreateSensor(
        RegisterSensorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name)
            || string.IsNullOrWhiteSpace(request.Type)
            || !double.IsFinite(request.Threshold))
        {
            return BadRequest("Thong tin khong hop le");
        }

        var sensor = Database.RegisterSensor(
            request.Name,
            request.Type,
            request.Threshold
        );

        return Ok(sensor);
    }

    [HttpGet]
    public IActionResult GetSensors()
    {
        return Ok(Database.GetSensors());
    }

    [HttpPost("{id}/readings")]
    public IActionResult AddReading(
        int id, ReadingRequest request)
    {
        var sensor = Database.GetSensor(id);

        if (sensor == null)
            return NotFound("Khong tim thay cam bien");

        if (!request.Value.HasValue
            || !double.IsFinite(request.Value.Value))
        {
            return BadRequest("Gia tri khong hop le");
        }

        var message = new ReadingMessage(
            Guid.NewGuid(),
            id,
            request.Value.Value,
            DateTimeOffset.UtcNow,
            sensor.Threshold
        );

        try
        {
            var rabbitMQ = new RabbitMQService();

            rabbitMQ.SendMessage(message);

            return Accepted(message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

            return StatusCode(
                503, "RabbitMQ khong kha dung");
        }
    }

    [HttpGet("{id}/readings/latest")]
    public IActionResult GetLatest(int id)
    {
        var reading = Database.GetReadings(
            id, latestOnly: true).FirstOrDefault();

        if (reading == null)
            return NotFound();

        return Ok(reading);
    }

    [HttpGet("{id}/readings")]
    public IActionResult GetReadings(
        int id,
        DateTimeOffset? from,
        DateTimeOffset? to)
    {
        if (Database.GetSensor(id) == null)
            return NotFound();

        if (from.HasValue && to.HasValue
            && from.Value > to.Value)
        {
            return BadRequest(
                "Khoang thoi gian khong hop le");
        }

        return Ok(Database.GetReadings(id, from, to));
    }
}

public record RegisterSensorRequest(
    string Name,
    string Type,
    double Threshold
);

public record ReadingRequest(double? Value);