using System.Net.Http.Json;

using var client = new HttpClient();

client.BaseAddress = new Uri("http://localhost:5000");

var sensors = new[]
{
    new
    {
        name = "Cam bien nhiet do 01",
        type = "Temperature",
        threshold = 40.0
    },
    new
    {
        name = "Cam bien do am 02",
        type = "Humidity",
        threshold = 80.0
    },
    new
    {
        name = "Cam bien nhiet do 03",
        type = "Temperature",
        threshold = 40.0
    }
};

var registeredSensors = new List<SensorInfo>();

foreach (var item in sensors)
{
    var response = await client.PostAsJsonAsync(
        "/sensors", item);

    response.EnsureSuccessStatusCode();

    var sensor = await response.Content
        .ReadFromJsonAsync<SensorInfo>();

    registeredSensors.Add(sensor!);

    Console.WriteLine(
        $"Da dang ky: {sensor!.Name} - ID: {sensor.Id}");
}

var random = new Random();

while (true)
{
    foreach (var sensor in registeredSensors)
    {
        double value;

        if (sensor.Type == "Humidity")
        {
            value = 50 + random.NextDouble() * 45;
        }
        else
        {
            value = 20 + random.NextDouble() * 35;
        }

        value = Math.Round(value, 2);

        var response = await client.PostAsJsonAsync(
            $"/sensors/{sensor.Id}/readings",
            new { value });

        Console.WriteLine(
            $"{DateTime.Now:HH:mm:ss} - " +
            $"{sensor.Name} - " +
            $"Gia tri: {value} - " +
            $"HTTP: {(int)response.StatusCode}");
    }

    await Task.Delay(5000);
}

class SensorInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public double Threshold { get; set; }
}