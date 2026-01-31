namespace htask5;

public class Counter
{
    public double Value{get;set;}

    public Counter(double value)
    {
        Value = value;
    }
    public void Decrement()
    {
        if (Value > 0)
        {
            Value--;
        }
    }
    public void Reset()
    {
        Value = 0;
    }
    public void PrintValue()
    {
        Console.WriteLine($"Value: {Value}");
    }
}
