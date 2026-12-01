public class PressureSensor : ISensor
{
    private Random random = new Random();

    public double ReadValue()
    {
        return Math.Round(random.NextDouble() * 60 + 30, 1);
    }
}