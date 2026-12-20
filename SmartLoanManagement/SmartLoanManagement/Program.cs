Console.WriteLine("========== Enter Client Data ==========");

Console.Write("Application date (DD/MM/YYYY): ");
string applicationDateInput = Console.ReadLine();

Console.Write("Full name: ");
string fullNameInput = Console.ReadLine();

Console.Write("National ID: ");
string nationalIdInput = Console.ReadLine();

Console.Write("Email: ");
string emailInput = Console.ReadLine();

Console.Write("Date of birth (DD/MM/YYYY): ");
string dateOfBirthInput = Console.ReadLine();

Console.Write("Employment start date (DD/MM/YYYY): ");
string employmentStartDateInput = Console.ReadLine();

Console.Write("Monthly net income: ");
string monthlyNetIncomeInput = Console.ReadLine();

Console.Write("Monthly living expenses: ");
string monthlyLivingExpensesInput = Console.ReadLine();

Console.Write("Existing monthly debt payments: ");
string existingMonthlyDebtPaymentsInput = Console.ReadLine();

Console.Write("Requested financing amount: ");
string requestedFinancingAmountInput = Console.ReadLine();

Console.Write("Financing duration in months: ");
string financingDurationMonthsInput = Console.ReadLine();

Console.Write("Annual interest rate (%): ");
string annualInterestRateInput = Console.ReadLine();

applicationDateInput = applicationDateInput.Trim();
fullNameInput = fullNameInput.Trim();
nationalIdInput = nationalIdInput.Trim();
emailInput = emailInput.Trim();
dateOfBirthInput = dateOfBirthInput.Trim();
employmentStartDateInput = employmentStartDateInput.Trim();
monthlyNetIncomeInput = monthlyNetIncomeInput.Trim();
monthlyLivingExpensesInput = monthlyLivingExpensesInput.Trim();
existingMonthlyDebtPaymentsInput = existingMonthlyDebtPaymentsInput.Trim();
requestedFinancingAmountInput = requestedFinancingAmountInput.Trim();
financingDurationMonthsInput = financingDurationMonthsInput.Trim();
annualInterestRateInput = annualInterestRateInput.Trim();

fullNameInput = fullNameInput.ToLower();

string formattedFullName = "";
bool capitalizeNextLetter = true;

for (int i = 0; i < fullNameInput.Length; i++)
{
    char currentLetter = fullNameInput[i];

    if (currentLetter == ' ')
    {
        formattedFullName += currentLetter;
        capitalizeNextLetter = true;
    }
    else if (capitalizeNextLetter)
    {
        formattedFullName += char.ToUpper(currentLetter);
        capitalizeNextLetter = false;
    }
    else
    {
        formattedFullName += currentLetter;
    }
}

fullNameInput = formattedFullName;

