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
