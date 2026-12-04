namespace IndustrialIoT.API.Models;

public class SensorReading
{
    public int ReadingId { get; set; }

    public int MachineId { get; set; }

    public double Temperature { get; set; }

    public double Humidity { get; set; }

    public double Pressure { get; set; }

    public string Status { get; set; } = string.Empty;

    public string ReadingTime { get; set; } = string.Empty;

    public Machine? Machine { get; set; }
}