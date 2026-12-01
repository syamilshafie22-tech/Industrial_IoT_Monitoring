public class MachineMonitor
{
    public List<Machine> Machines { get; private set; }

    public MachineMonitor()
    {
        Machines = new List<Machine>();
    }

    public void GenerateMachines(int numberOfMachines)
    {

        for (int i = 1; i <= numberOfMachines; i++)
        {
            Machine machine = new Machine(
            $"MACHINE-{i:000}",
            new TemperatureSensor(),
            new HumiditySensor(),
            new PressureSensor()
            );

            machine.GenerateReadings();
            machine.CheckStatus();

            Machines.Add(machine);
        }
    }
}