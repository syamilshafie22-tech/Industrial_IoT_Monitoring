Console.WriteLine("================================");
Console.WriteLine("   INDUSTRIAL IoT MONITORING");
Console.WriteLine("================================");

// Create a list to store machines
MachineMonitor monitor = new MachineMonitor();

monitor.GenerateMachines(3);

// Simulate a faulty sensor
monitor.Machines[0].Temperature = -999;
monitor.Machines[0].Humidity = 150;
monitor.Machines[0].Pressure = -10;

// Display all machines
foreach (Machine machine in monitor.Machines)
{
    List<string> errors = machine.ReadSensor();

    Console.WriteLine($"Machine ID: {machine.MachineID}");

    if (errors.Count > 0)
    {
        foreach (string error in errors)
        {
            Console.WriteLine($"ERROR: {error}");
        }

        Console.WriteLine("Status: Sensor Fault");
    }
    else
    {
        machine.CheckStatus();

        Console.WriteLine($"Temperature: {machine.Temperature:F1} °C");
        Console.WriteLine($"Humidity: {machine.Humidity:F1}%");
        Console.WriteLine($"Pressure: {machine.Pressure:F1} kPa");
        Console.WriteLine($"Status: {machine.Status}");
    }

    Console.WriteLine("--------------------------------");
}
