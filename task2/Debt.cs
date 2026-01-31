namespace task2;

public class Debt
{
    public double Balance{get;set;}
    public double InterestedBalance{get;set;}

    public Debt(double InitialBalance, double InitialInterestedBalance)
    {
        Balance = InitialBalance;
        InterestedBalance = InitialInterestedBalance;
    }
    public void WaitOneYear()
    {
        Balance *= InterestedBalance;
    }

    public void PrintBalance()
    {
        Console.WriteLine($"Balance: {Balance}");
    }

}
