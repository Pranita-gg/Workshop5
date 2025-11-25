using Workshop5;

namespace Workshop5
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            /* 
            // Task 1
             BankAccount newAccount = new BankAccount(25461, 20000);
             Console.WriteLine("My account number is : " + newAccount.AccountNumber);
             Console.WriteLine("My balance is : " + newAccount.Balance);

             newAccount.Deposit(5000);
             Console.WriteLine("Balance after deposit : " + newAccount.Balance);

             newAccount.Withdraw(2000);
             Console.WriteLine("Balance after withdraw : " + newAccount.Balance);


             // Task 2
             // Creating Car object
             Car car = new Car();
             car.Brand = "Toyota";
             car.Speed = 180;
             car.Seats = 5;

             Console.WriteLine("=== Car Info ===");
             car.Start();
             car.DisplayInfo();
             car.Stop();

             Console.WriteLine();

             // Creating Motorcycle object
             Motorcycle bike = new Motorcycle();
             bike.Brand = "Yamaha";
             bike.Speed = 150;
             bike.HasCarrier = true;

             Console.WriteLine("=== Motorcycle Info ===");
             bike.Start();
             bike.DisplayInfo();
             bike.Stop();


            // Task3
            Printer printer = new Printer();

            // Calling overloaded method with string
            printer.Print("Hello World!");

            // Calling overloaded method with int
            printer.Print(123);

            // Calling overloaded method with string + int
            printer.Print("Repeated message", 3);

            //Task3
            NepaliTeacher nt = new NepaliTeacher();
            nt.Name = "Ram";
            Console.WriteLine("Nepali Teacher:");
            Console.WriteLine("Name: " + nt.Name);
            nt.Teaching();
            nt.SalaryInfo();

            Console.WriteLine();

            // English Teacher
            EnglishTeacher et = new EnglishTeacher();
            et.Name = "John";
            Console.WriteLine("English Teacher:");
            Console.WriteLine("Name: " + et.Name);
            et.Teaching();     // Inherited from base class
            et.SalaryInfo();   // Cannot be overridden

           

            //Task4
            // Car object
            Vehicles cars = new Cars();
            Console.WriteLine("----- Car -----");
            cars.Display();
            cars.StartEngine();
            cars.StopEngine();

            Console.WriteLine();

            // Bike object
            Vehicles bike = new Bikes();
            Console.WriteLine("----- Bike -----");
            bike.Display();
            bike.StartEngine();
            bike.StopEngine();

          */
            //Task5
            // Create store object
            ElectronicsStore store = new ElectronicsStore();

            // Create Laptop and Smartphone objects
            Laptop laptop = new Laptop("Apple MacBook Pro", 250000);
            Smartphone phone = new Smartphone("Samsung Galaxy S23", 120000);

            // Add them to the store
            store.AddDevice(laptop);
            store.AddDevice(phone);

            Console.WriteLine();

            // Display all device details
            store.ShowAllDeviceDetails();

            Console.ReadLine();

        }
    }
}