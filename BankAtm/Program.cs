

int attempts = 3;
int pin = 1234;
decimal openingBalance = 15000m;
decimal balance = 15000m;
int note200 = 20;
int note100 = 30;
decimal atmBalance = (note100 * 100) + (note200 * 200);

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



decimal minWithdraw = 100m;
decimal maxWithdraw = 5000m;
decimal limitDaily = 10000m;
decimal totalWithdraw = 0m;
decimal availableLimit = limitDaily - totalWithdraw;
decimal lasteatWithdraw = 0m;

decimal totalDeposit = 0m;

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
            Console.WriteLine("Enter Amount");
            if (!int.TryParse(Console.ReadLine(), out int amount))
            {
                Console.WriteLine("Not Valid Value Try again"); continue;
            }
            else
            {

                if (amount > maxWithdraw || amount < minWithdraw || amount > atmBalance || amount > balance)
                {
                    Console.WriteLine("Can't Continue this process ");
                    break;

                }

                //if (amount > lasteatWithdraw)
                //{
                //    Console.WriteLine("");
                //    break;

                //}
                if (availableLimit < amount)
                {
                    Console.WriteLine("Limit Daily Ended"); break;
                }
                int amountNote200 = amount / 200;
                int amountNote100 = amount / 100;
                if (amount % 200 == 0)
                {
                    if (amountNote200 <= note200)
                    {
                        note200 -= amountNote200;
                        Console.WriteLine($"Take : {amountNote200} x 200");
                        atmBalance -= note200;
                        balance -= amount;
                        totalWithdraw += amount;
                        availableLimit = limitDaily - totalWithdraw;
                        break;
                    }
                    else
                    {
                        int takeNote200 = note200;
                        int takeNote100 = amountNote100 - (2 * takeNote200);

                        note200 -= takeNote200;
                        note100 -= takeNote100;
                        atmBalance -= note200 + note100;
                        balance -= amount;
                        totalWithdraw += amount;
                        availableLimit = limitDaily - totalWithdraw;
                        Console.WriteLine($"Take : {takeNote200} x 200 + {takeNote100}x100 ");

                        break;
                    }

                }
                else
                {
                    if (note100 < amountNote100)
                    {
                        Console.WriteLine("Note of 100 Not Available");
                        break;
                    }

                    if (amountNote200 < note200)
                    {
                        int takeNote200 = amountNote200;
                        int takeNote100 = amountNote100 - (2 * takeNote200);
                        note200 -= takeNote200;
                        note100 -= takeNote100;
                        atmBalance = note200 + note100;
                        balance -= amount;
                        totalWithdraw += amount;
                        availableLimit = limitDaily - totalWithdraw;

                        Console.WriteLine($"Take : {takeNote200} x 200 + {takeNote100}x100 ");
                    }
                }

            }
            Console.WriteLine("withdraw");
            break;
        case 3:
            Console.WriteLine("Deposit");
            Console.WriteLine("Enter numof notes :");
            bool numOfDeposit = int.TryParse(Console.ReadLine(), out int result);
            if (numOfDeposit && result != 0)
            {
                decimal depositedAmount = 0;
                int depoiitNote100 = 0;
                int depoiitNote200 = 0;

                for (int i = 1; i <= result; i++)
                {
                    Console.Write($" Enter aValue of nots {i}");

                    if (!int.TryParse(Console.ReadLine(), out int note))
                    {
                        Console.WriteLine("InValid Value");
                    }
                    if (note == 100)
                    {
                        totalDeposit += 100;
                        depoiitNote100++;
                    }
                    else if (note == 200)
                    {
                        totalDeposit += 200;
                        depoiitNote200++;
                    }
                    else
                    {
                        Console.WriteLine("Only Note: 100 and 200 Allowed ");
                    }



                    

                }
                balance += totalDeposit;
                note100 += depoiitNote100;
                note200 += depoiitNote200;
                Console.WriteLine(balance);

            }
            break;
        case 4:


            Console.WriteLine("===== SESSION SUMMARY =====");
            
            Console.WriteLine($"Opening balance : {openingBalance}");

            Console.WriteLine($"Total withdrawn: {totalWithdraw}");
            Console.WriteLine($"Tatal Deposited : {totalDeposit}");
            //decimal finalBalance;
            Console.WriteLine($"Final balance: {balance}");

            string balanceStatus = string.Empty;
            if (openingBalance>balance)
            {
                balanceStatus = "decreased";
            }else if (openingBalance < balance)
            {
                balanceStatus = "increased";
            }
            else
            {
                balanceStatus = "unchanged";
            }

                Console.WriteLine($"Balance status : {balanceStatus}");
            Console.WriteLine("End System");
            break;

        default:
            Console.WriteLine("InValid Choice");
            break;
    }

}
while (choice != 4);









