short PIN = 1234;
short NumberOfTries = 3;
bool flag = false;
Console.WriteLine("Please enter your PIN:");
int.TryParse(Console.ReadLine(), out int enteredPIN);
while (NumberOfTries > 0)
{
    if (enteredPIN == PIN)
    {
        Console.WriteLine("Access granted.");
        flag = true;
        break;
    }
    else
    {
        NumberOfTries--;
        if (NumberOfTries > 0)
        {
            Console.WriteLine($"Incorrect PIN. You have {NumberOfTries} tries left. Please try again:");
            int.TryParse(Console.ReadLine(), out enteredPIN);
        }
        else
        {
            Console.WriteLine("Access denied. No tries left.");
        }
    }
}
decimal balance = 15000.00m;
byte choice = 0;
int type200 = 20;
int type100 = 30;
decimal withdrawTaken = 0m;
decimal depAmount = 0m;
while (flag == true && choice != 4)
{
    Console.WriteLine("[1] Check Balance");
    Console.WriteLine("[2] Withdraw Money");
    Console.WriteLine("[3] Deposit Money");
    Console.WriteLine("[4] Exit");
    Console.WriteLine("Please enter Your Choice:");
    byte.TryParse(Console.ReadLine(), out choice);
    if (choice == 1)
    {
        Console.WriteLine($"Your balance is: {balance:F2}");
    }
    else if (choice == 2)
    {
        
    }
    else if (choice == 3)
    {
        
    }
    else if (choice == 4)
    {
       }
    else
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }
}