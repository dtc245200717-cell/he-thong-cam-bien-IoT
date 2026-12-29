using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SensorAPI.Hubs;

namespace SensorAPI.Controllers;

public class NotificationPayload
{
    public Guid MessageId { get; set; }
    public int SensorId { get; set; }
    public double Value { get; set; }
    public double Threshold { get; set; }
    public bool IsAlert { get; set; }
    public DateTime Timestamp { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IHubContext<SensorHub> _hubContext;

    public NotificationsController(IHubContext<SensorHub> hubContext)
    {
        _hubContext = hubContext;
    }

    // MonitorWorker gọi endpoint này để đẩy dữ liệu & cảnh báo real-time
    [HttpPost("broadcast")]
    public async Task<IActionResult> BroadcastReading([FromBody] NotificationPayload data)
    {
        // 1. Phát dữ liệu mới nhất lên tất cả Dashboard qua SignalR
        await _hubContext.Clients.All.SendAsync("ReceiveSensorData", data);

        // 2. Nếu vượt ngưỡng, phát thêm sự kiện cảnh báo riêng
        if (data.IsAlert)
        {
            var alertMessage = new
            {
                data.SensorId,
                data.Value,
                data.Threshold,
                data.Timestamp,
                Message = $"CANH BAO: Cam bien {data.SensorId} dat gia tri {data.Value} (nguong: {data.Threshold})"
            };

            await _hubContext.Clients.All.SendAsync("ReceiveAlert", alertMessage);
            Console.WriteLine($"[Notification] Da phat canh bao SignalR: {alertMessage.Message}");
        }

        return Ok(new { sent = true });
    }
}