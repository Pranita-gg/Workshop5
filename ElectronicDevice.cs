public abstract class ElectronicDevice
{
    // Private fields (Encapsulation)
    private string brand;
    private double price;

    // Public properties to access private fields
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    // Constructor
    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    // Abstract method
    public abstract void ShowInfo();
}

public class Laptop : ElectronicDevice
{
    // Constructor calling base class constructor
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    // Unique method
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is now turned on.");
    }

    // Overriding ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("Laptop Details:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: Rs. {Price}");
    }
}

public class Smartphone : ElectronicDevice
{
    // Constructor calling base class constructor
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

    // Unique method
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled.");
    }

    // Overriding ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone Details:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: Rs. {Price}");
    }
}



public class ElectronicsStore
{
    // List to store all devices
    private List<ElectronicDevice> devices;

    // Constructor
    public ElectronicsStore()
    {
        devices = new List<ElectronicDevice>();
    }

    // Add a device to the store
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to store.");
    }

    // Remove a device from the store
    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
        {
            Console.WriteLine($"{device.Brand} removed from store.");
        }
        else
        {
            Console.WriteLine("Device not found in store.");
        }
    }

    // Display all device details + downcast
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("=== All Devices in Store ===");

        foreach (var device in devices)
        {
            device.ShowInfo();   // Calls overridden methods

            // Downcasting to call child-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }

            Console.WriteLine();
        }
    }
}