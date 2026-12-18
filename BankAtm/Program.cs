

int attempts = 3;
int pin = 1234;

decimal balance = 15000m;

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


}
int choice;
do
{


    Console.WriteLine("Welcome to the ATM");
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw");
    Console.WriteLine("3. Deposit");
    Console.WriteLine("4. Exit");
    Console.WriteLine("Choese your option :");


    var isValid = int.TryParse(Console.ReadLine(), out choice);
    if (!isValid)
    {
        Console.WriteLine("Not Valid Choese");
        continue;
    }
    switch (choice)
    {
        case 1:
            Console.WriteLine($"Balance: {balance}");
            break;
        case 2:
            Console.WriteLine("withdraw");
            break;
        case 3:
            Console.WriteLine("Deposit"); break;
        case 4:
            Console.WriteLine("End System");
            break;

        default:
            Console.WriteLine("InValid Choice");
            break;
    }

}
while (choice != 4);









