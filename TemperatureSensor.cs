public class TemperatureSensor : ISensor
{
    private Random random = new Random();

    public double ReadValue()
    {
        return Math.Round(random.NextDouble() * 80 + 20, 1);
    }
}