namespace IndustrialIoT.API.Models;

public class Machine
{
    public int MachineId { get; set; }

    public string MachineName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public List<SensorReading> SensorReadings { get; set; } = new();
}
