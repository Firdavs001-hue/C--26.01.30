namespace htask4;

public class Product
{
    public string Name{get;set;}=string.Empty;
    public double Price{get;set;}
    public int Quantity{get;set;}
    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
    public void PrintProduct()
    {
        Console.WriteLine($"Name: {Name}, Price: {Price}, Quantity: {Quantity}.");
        Console.WriteLine($"You have to pay ${Quantity*Price}");
    }
}
