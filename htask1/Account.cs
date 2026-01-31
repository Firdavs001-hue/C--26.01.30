namespace htask1;

public class Account
{
    public double Balance{get;set;}
    public string Name{get;set;} = string.Empty;
    public Account()
    {
        Balance = 100.0;
    }
    public Account(double balance)
    {
        Balance = balance;
    }
    public Account(string name)
    {
        Name = name;
        Balance = 100.0;
    }
    public Account(double balance,string name)
    {
        Balance = balance;
        Name = name;
    }
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance +=amount;
        }
    }
    public void PrintBalance()
    {
        Console.WriteLine($"In your balance you have ${Balance}");
    }
    public void WithDraw(double amount)
    {
        Balance -= amount;
    }

    public override string ToString()
    {
        return $"{Name} has ${Balance} in his account.";
    }

}
