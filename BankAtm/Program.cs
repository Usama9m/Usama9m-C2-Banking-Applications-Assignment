

int attempts = 3;
int pin = 1234;
Console.WriteLine($"Enter Your PIN :");
int.TryParse(Console.ReadLine(), out int outPin);
if (outPin == 0)
{
    Console.WriteLine("Invalid input. Please enter a valid PIN.");
}
else
{

    while (outPin != pin && attempts > 1)
    {
        attempts--;
        Console.WriteLine($"Wrong PIN. attempts left:{attempts}");
        Console.WriteLine($"Enter Your PIN :");
        int.TryParse(Console.ReadLine(), out int outputPin);
        if (outputPin == 0)
            Console.WriteLine("Invalid input. Please enter a valid PIN.");
    }
    Console.WriteLine("Welcome to the ATM");
}
