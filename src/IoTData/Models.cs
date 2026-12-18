namespace IoTData;

public record Sensor(
    int Id,
    string Name,
    string Type,
    double Threshold
);

public record SensorReading(
    int Id,
    int SensorId,
    double Value,
    DateTimeOffset Timestamp,
    double Threshold,
    bool IsAlert
);

public record ReadingMessage(
    Guid MessageId,
    int SensorId,
    double Value,
    DateTimeOffset Timestamp,
    double Threshold
);