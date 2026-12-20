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
        Console.WriteLine("Please enter the amount to withdraw:");
        decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount);
        if (withdrawAmount < 100m || withdrawAmount > 5000m || withdrawAmount % 100m != 0m)
        {
            Console.WriteLine("Invalid withdrawal amount. Amount must be between 100 and 5000 and a multiple of 100.");
        }
        else if (withdrawAmount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else if (withdrawTaken + withdrawAmount > 10000m)
        {
            Console.WriteLine("Daily withdrawal limit exceeded.");
        }
        else
        {
            int amountToDispense = (int)withdrawAmount;
            int max200Needed = amountToDispense / 200;
            int notes200ToUse = max200Needed <= type200 ? max200Needed : type200;
            int remainingAfter200 = amountToDispense - (notes200ToUse * 200);
            int notes100ToUse = remainingAfter200 / 100;

            if (remainingAfter200 % 100 != 0 || notes100ToUse > type100)
            {
                Console.WriteLine("ATM does not have enough cash to dispense this amount.");
            }
            else
            {
                type200 -= notes200ToUse;
                type100 -= notes100ToUse;
                balance -= withdrawAmount;
                withdrawTaken += withdrawAmount;
                Console.WriteLine($"Withdrawal successful. New balance is: {balance:F2} , you have recieved {notes200ToUse} notes of 200 and {notes100ToUse} notes of 100.");
            }
        }
    }
    else if (choice == 3)
    {
        Console.WriteLine("Please enter the number of notes to deposit:");
        int.TryParse(Console.ReadLine(), out int depositAmount);
        decimal currentDepositTotal = 0m;
        int currentNotes200 = 0;
        int currentNotes100 = 0;

        for (int i = 0; i < depositAmount; i++)
        {
            int.TryParse(Console.ReadLine(), out int note);
            if (note == 200)
            {
                if (currentDepositTotal + 200m > 20000m)
                {
                    Console.WriteLine("Deposit limit exceeded. You can only deposit up to 20,000 at a time.");
                    break;
                }
                currentNotes200++;
                currentDepositTotal += 200m;
            }
            else if (note == 100)
            {
                if (currentDepositTotal + 100m > 20000m)
                {
                    Console.WriteLine("Deposit limit exceeded. You can only deposit up to 20,000 at a time.");
                    break;
                }
                currentNotes100++;
                currentDepositTotal += 100m;
            }
            else
            {
                Console.WriteLine("Invalid note denomination. Please enter either 100 or 200.");
            }
        }

        if (currentDepositTotal > 0m)
        {
            type200 += currentNotes200;
            type100 += currentNotes100;
            balance += currentDepositTotal;
            depAmount += currentDepositTotal;
            Console.WriteLine($"Deposit successful.the Amount Taken is: {currentDepositTotal:F2}. New balance is: {balance:F2}");
        }
        else
        {
            Console.WriteLine("No valid notes were deposited. Balance remains unchanged.");
        }

    }
    else if (choice == 4)
    {
        Console.WriteLine($"Opening Balance = {15000.00m:F2}");
        Console.WriteLine($"Total Withdrawan = {withdrawTaken:F2}");
        Console.WriteLine($"Total Deposited = {depAmount:F2}");
        Console.WriteLine($"Final Balance = {balance:F2}");
        if (balance < 15000.00m)
        {
            Console.WriteLine("Decreased");
        }
        else if (balance > 15000.00m)
        {
            Console.WriteLine("Increased");
        }
        else
        {
            Console.WriteLine("Unchanged");
        }

        Console.WriteLine("Thank you for using our ATM. Goodbye!");
    }
    else
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }

}
    else
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }
}