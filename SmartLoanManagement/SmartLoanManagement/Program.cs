using System;
using System.Globalization;



Console.Write("Application Date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Full Name: ");
string fullName = Console.ReadLine();

Console.Write("National ID: ");
string nationalId = Console.ReadLine();

Console.Write("Email: ");
string email = Console.ReadLine();

Console.Write("Date of Birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);



Console.Write("Employment Start Date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(
    Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Monthly Net Income: ");
decimal monthlyNetIncome = decimal.Parse(
    Console.ReadLine(), CultureInfo.InvariantCulture);

Console.Write("Monthly Living Expenses: ");
decimal monthlyLivingExpenses = decimal.Parse(
    Console.ReadLine(), CultureInfo.InvariantCulture);

Console.Write("Existing Monthly Debt Payments: ");
decimal existingMonthlyDebtPayments = decimal.Parse(
    Console.ReadLine(), CultureInfo.InvariantCulture);



Console.Write("Requested Financing Amount: ");
decimal requestedFinancingAmount = decimal.Parse(
    Console.ReadLine(), CultureInfo.InvariantCulture);

Console.Write("Financing Duration in Months: ");
int financingDurationMonths = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.Write("Annual Interest Rate (%): ");
decimal annualInterestRate = decimal.Parse(
    Console.ReadLine(), CultureInfo.InvariantCulture);

