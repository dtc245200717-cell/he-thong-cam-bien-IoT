namespace IoTData;

public record SensorAlert(
    Guid MessageId,
    int SensorId,
    double Value,
    double Threshold,
    DateTimeOffset Timestamp,
    string Message
);