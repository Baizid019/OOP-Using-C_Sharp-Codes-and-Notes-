class Program
{
    enum Level
    {
        Low,
        Medium,
        High
    }
    enum Months
    {
        January,    // 0
        February,   // 1
        March,      // 2
        April,      // 3
        May,        // 4
        June,       // 5
        July        // 6
    }

    static void Main(string[] args)
    {
        Level myVar = Level.Medium;
        Console.WriteLine(myVar);

        // Enum Values are of type int by default, starting with 0 for the first member and so on.
        int myNum = (int)Months.April;
        Console.WriteLine(myNum);

        // Enums are often used in switch statements to check for corresponding values:
        switch (myVar)
        {
            case Level.Low:
                Console.WriteLine("Low level");
                break;
            case Level.Medium:
                Console.WriteLine("Medium level");
                break;
            case Level.High:
                Console.WriteLine("High level");
                break;
        }
    }
}