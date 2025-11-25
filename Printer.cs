public class Printer
{
    // Overloaded method 1: accepts a string
    public void Print(string message)
    {
        Console.WriteLine("Message: " + message);
    }

    // Overloaded method 2: accepts an int
    public void Print(int number)
    {
        Console.WriteLine("Number: " + number);
    }

    // Overloaded method 3: accepts a string and an int
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}