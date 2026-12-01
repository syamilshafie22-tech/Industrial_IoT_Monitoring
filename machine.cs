public enum MachineStatus
{
    Unknown,
    Normal,
    Warning,
    Alert,
    SensorFault
}
public class Machine
{
    public string MachineID { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public double Pressure { get; set; }
    public MachineStatus Status { get; private set; } = MachineStatus.Unknown;
    public Machine(string machineID, ISensor temperatureSensor, ISensor humiditySensor, ISensor pressureSensor)
{
    MachineID = machineID;
    TemperatureSensor = temperatureSensor;
    HumiditySensor = humiditySensor;
    PressureSensor = pressureSensor;
}
    public ISensor TemperatureSensor { get; set; }
    public ISensor HumiditySensor { get; set; }
    public ISensor PressureSensor { get; set; }

public void CheckStatus()
{
    if (!ValidateReadings())
    {
        Status = MachineStatus.SensorFault;
        return;
    }

    if (Temperature < 60)
    {
        Status = MachineStatus.Normal;
    }
    else if (Temperature < 80)
    {
        Status = MachineStatus.Warning;
    }
    else
    {
        Status = MachineStatus.Alert;
    }
}

    public void GenerateReadings()
{
    Temperature = TemperatureSensor.ReadValue();
    Humidity = HumiditySensor.ReadValue();
    Pressure = PressureSensor.ReadValue();
}

public List<string> RefreshReadings()
{
    GenerateReadings();

    List<string> errors = ReadSensor();

    if (errors.Count > 0)
    {
        Status = MachineStatus.SensorFault;
    }
    else
    {
        CheckStatus();
    }

    return errors;
}
public bool ValidateReadings()
{
    if (Temperature < 0 || Temperature > 120)
    {
        return false;
    }

    if (Humidity < 0 || Humidity > 100)
    {
        return false;
    }

    return true;
}
public List<string> ReadSensor()
{
    List<string> errors = new List<string>();

    if (Temperature < 0)
    {
        errors.Add("Temperature sensor disconnected!");
    }

    if (Humidity < 0 || Humidity > 100)
    {
        errors.Add("Humidity sensor failure!");
    }

    if (Pressure <= 0)
    {
        errors.Add("Pressure sensor failure!");
    }

    return errors;
}

}
