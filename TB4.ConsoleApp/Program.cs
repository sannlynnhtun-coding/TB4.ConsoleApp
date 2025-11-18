// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//Car car = new Car();
//Console.WriteLine(car.color);

//Product product = new Product(1, "Apple", 1000);

////product.Price = 1000;
//product.SetPrice(1000);

//public class Car
//{
//    public string color = "red"; // private
//}

Account account = new Account("Ko Lin", 3000);
account.Balance += 6000;

Console.ReadLine();

public class Car2
{
    public string Color = "";
}

public class Product
{
    public Product(int id, string productName, decimal price)
    {

    }
    public int Id { get; set; }
    public string ProductName;
    private decimal Price;
    public void SetPrice(decimal price)
    {
        Price = price;
    }
}

public class Car
{
    public string model;
    public string color;
    public int year;

    // Create a class constructor with multiple parameters
    public Car(string modelName, string modelColor, int modelYear)
    {
        model = modelName;
        color = modelColor;
        year = modelYear;
    }
}

public class Account
{
    public Account(string name, decimal balance)
    {
        Name = name;
        Balance = balance;
    }

    private string name; // field
    public string Name   // property
    {
        get { return name; }
        set { name = value; }
    }

    private decimal balance; // field
    public decimal Balance   // property
    {
        get
        {
            //
            return balance;
        }
        set
        {
            Set();
            Console.WriteLine("Old Value: " + balance);
            balance = value;
            Console.WriteLine("New Value: " + balance);
        }
    }

    private void Set()
    {
        Console.WriteLine("heehee");
    }
}