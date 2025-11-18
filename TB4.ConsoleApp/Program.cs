// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

try
{
    int[] myNumbers = { 1, 2, 3 };
    Console.WriteLine(myNumbers[10]);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.ToString());
}

string userType2 = "admiN";

EnumUserType userType = EnumUserType.Admin;
switch (userType)
{
    case EnumUserType.Admin:
        // create / read / update / delete
        break;
    case EnumUserType.Parent:
        // read
        break;
    case EnumUserType.Student:
        // read
        break;
    case EnumUserType.None:
    default:
        break;
}

string result = userType switch
{
    EnumUserType.Admin => "The color is red.",
    EnumUserType.Parent => "The color is green.",
    EnumUserType.Student => "The color is blue.",
    _ => "Unknown color." // Discard pattern for default case
};

//Car car = new Car();
//Console.WriteLine(car.color);

//Product product = new Product(1, "Apple", 1000);

////product.Price = 1000;
//product.SetPrice(1000);

//public class Car
//{
//    public string color = "red"; // private
//}

//Account account = new Account("Ko Lin", 3000);
//account.Balance += 6000;

//File.WriteAllText("test.txt", "hello heehee");
//string text = File.ReadAllText("test.txt");
//Console.WriteLine(text);    

//string name = nameof(EnumTransferType.Transfer);
//Console.WriteLine(EnumTransferType.Transfer.ToString());

//EnumTransferType enumTransferType = EnumTransferType.None;
//switch (enumTransferType)
//{
//    case EnumTransferType.Transfer:
//        break;
//    case EnumTransferType.OtherBankTransfer:
//        break;
//    case EnumTransferType.ScheduleTranfer:
//        break;
//    case EnumTransferType.None:
//    default:
//        throw new Exception("Invalid TransferType.");
//}

//string transferType = "Transfer";
//switch (transferType)
//{
//    default:
//        break;
//}

//int number = (int)EnumTransferType.Transfer;
//switch (number)
//{
//    default:
//        break;
//}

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

class Vehicle  // base class (parent) 
{
    public string brand = "Ford";  // Vehicle field
    public void honk()             // Vehicle method 
    {
        Console.WriteLine("Tuut, tuut!");
    }
}

class Car3 : Vehicle  // derived class (child)
{
    public string modelName = "Mustang";  // Car field
}

// Abstract class
abstract class Animal
{
    // Abstract method (does not have a body)
    public abstract void animalSound();
    // Regular method
    public void sleep()
    {
        Console.WriteLine("Zzz");
    }
}

class Pig : Animal
{
    public override void animalSound()
    {
       
    }
}

public interface ICRUDFlow
{
    void Create();
    void Read();
    void Edit();
    void Update();
    void Delete();
}

public class TownshipCRUD : ICRUDFlow
{
    public void Create()
    {
        throw new NotImplementedException();
    }

    public void Delete()
    {
        throw new NotImplementedException();
    }

    public void Edit()
    {
        throw new NotImplementedException();
    }

    public void Read()
    {
        throw new NotImplementedException();
    }

    public void Update()
    {
        throw new NotImplementedException();
    }
}

public enum EnumTransferType
{
    None,
    Transfer,
    OtherBankTransfer,
    ScheduleTranfer
}

public enum EnumUserType
{
    None,
    Admin,
    Parent,
    Student
}

public enum EnumStatusType
{
    None,
    Pending,
    Approved,
    Reject
}