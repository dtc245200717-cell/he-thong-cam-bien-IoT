using Microsoft.Data.Sqlite;

namespace IoTData;

public static class Database
{
    public static readonly string DbPath = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "IoTMonitoring",
        "iot.db"
    );

    private static SqliteConnection Connect()
    {
        Directory.CreateDirectory(
            Path.GetDirectoryName(DbPath)!);

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = DbPath,
            ForeignKeys = true
        };

        var connection = new SqliteConnection(
            builder.ToString());

        connection.Open();

        return connection;
    }

    public static void Initialize()
    {
        using var connection = Connect();
        using var cmd = connection.CreateCommand();

        cmd.CommandText = """
            PRAGMA journal_mode = WAL;

            CREATE TABLE IF NOT EXISTS Sensors (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Type TEXT NOT NULL,
                Threshold REAL NOT NULL,
                UNIQUE(Name, Type)
            );

            CREATE TABLE IF NOT EXISTS Readings (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                MessageId TEXT NOT NULL UNIQUE,
                SensorId INTEGER NOT NULL,
                Value REAL NOT NULL,
                Timestamp TEXT NOT NULL,
                Threshold REAL NOT NULL,
                IsAlert INTEGER NOT NULL,
                FOREIGN KEY (SensorId)
                    REFERENCES Sensors(Id)
            );

            CREATE INDEX IF NOT EXISTS IX_Readings
            ON Readings(SensorId, Timestamp);
            """;

        cmd.ExecuteNonQuery();

        Console.WriteLine($"Database: {DbPath}");
    }

    public static Sensor RegisterSensor(
        string name, string type, double threshold)
    {
        using var connection = Connect();
        using var cmd = connection.CreateCommand();

        cmd.CommandText = """
            INSERT INTO Sensors(Name, Type, Threshold)
            VALUES ($name, $type, $threshold)
            ON CONFLICT(Name, Type)
            DO UPDATE SET Threshold = excluded.Threshold
            RETURNING Id, Name, Type, Threshold;
            """;

        cmd.Parameters.AddWithValue("$name", name);
        cmd.Parameters.AddWithValue("$type", type);
        cmd.Parameters.AddWithValue(
            "$threshold", threshold);

        using var reader = cmd.ExecuteReader();

        reader.Read();

        return new Sensor(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetDouble(3)
        );
    }

    public static List<Sensor> GetSensors()
    {
        var sensors = new List<Sensor>();

        using var connection = Connect();
        using var cmd = connection.CreateCommand();

        cmd.CommandText = """
            SELECT Id, Name, Type, Threshold
            FROM Sensors ORDER BY Id;
            """;

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            sensors.Add(new Sensor(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetDouble(3)
            ));
        }

        return sensors;
    }

    public static Sensor? GetSensor(int id)
    {
        return GetSensors().Find(s => s.Id == id);
    }

    public static bool SaveReading(
        ReadingMessage message, bool isAlert)
    {
        using var connection = Connect();
        using var cmd = connection.CreateCommand();

        cmd.CommandText = """
            INSERT INTO Readings
            (MessageId, SensorId, Value,
             Timestamp, Threshold, IsAlert)
            VALUES
            ($messageId, $sensorId, $value,
             $timestamp, $threshold, $isAlert)
            ON CONFLICT(MessageId) DO NOTHING;
            """;

        cmd.Parameters.AddWithValue(
            "$messageId", message.MessageId.ToString());

        cmd.Parameters.AddWithValue(
            "$sensorId", message.SensorId);

        cmd.Parameters.AddWithValue(
            "$value", message.Value);

        cmd.Parameters.AddWithValue(
            "$timestamp",
            message.Timestamp.ToUniversalTime().ToString("O"));

        cmd.Parameters.AddWithValue(
            "$threshold", message.Threshold);

        cmd.Parameters.AddWithValue(
            "$isAlert", isAlert ? 1 : 0);

        return cmd.ExecuteNonQuery() > 0;
    }

    public static List<SensorReading> GetReadings(
        int sensorId,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        bool latestOnly = false)
    {
        var readings = new List<SensorReading>();

        using var connection = Connect();
        using var cmd = connection.CreateCommand();

        cmd.CommandText = """
            SELECT Id, SensorId, Value,
                   Timestamp, Threshold, IsAlert
            FROM Readings
            WHERE SensorId = $sensorId
            AND ($from IS NULL OR Timestamp >= $from)
            AND ($to IS NULL OR Timestamp <= $to)
            ORDER BY Timestamp DESC, Id DESC
            """;

        if (latestOnly)
            cmd.CommandText += " LIMIT 1";

        cmd.Parameters.AddWithValue(
            "$sensorId", sensorId);

        cmd.Parameters.AddWithValue(
            "$from", (object?)from?.ToUniversalTime()
                .ToString("O") ?? DBNull.Value);

        cmd.Parameters.AddWithValue(
            "$to", (object?)to?.ToUniversalTime()
                .ToString("O") ?? DBNull.Value);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            readings.Add(new SensorReading(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetDouble(2),
                DateTimeOffset.Parse(reader.GetString(3)),
                reader.GetDouble(4),
                reader.GetInt32(5) == 1
            ));
        }

        return readings;
    }
}