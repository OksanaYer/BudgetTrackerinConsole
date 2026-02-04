// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
using System.IO;
using BudgetTracker.Models;
using BudgetTracker.Services;
using System.Linq;


var dataDir = "data";
var logsDir = "logs";



Directory.CreateDirectory(dataDir);
Directory.CreateDirectory(logsDir);
var storage = new StorageService(dataDir);
var transactionService = new TransactionService(storage);

var logger = new LoggerService(logsDir);

transactionService.TransactionAdded += logger.OnTransactionAdded;
transactionService.TransactionRemoved += logger.OnTransactionRemoved;


// console
while (true)
{
    Console.Clear();
    Console.WriteLine("=== Budget Tracker ===");
    Console.WriteLine("A - Add transaction");
    Console.WriteLine("R - Remove transaction");
    Console.WriteLine("J - Generate report");
    Console.WriteLine("E - Exit");
    Console.Write("Choose option: ");

    var input = Console.ReadLine()?.ToUpper();

    switch (input)
    {
        case "A":
            AddTransaction();
            break;

        case "R":
            RemoveTransaction();
            break;

        case "J":
            GenerateReport();
            break;

        case "E":
            Console.WriteLine("The END");
            return;

        default:
            Console.WriteLine("Invalid choice.");
            Pause();
            break;
    }
}

// functions

void AddTransaction()
{
    Console.Write("Type (I = Income, E = Expense): ");
    var typeInput = Console.ReadLine()?.Trim().ToUpper();

    TransactionType type;

    if (typeInput == "I")
        type = TransactionType.Income;
    else if (typeInput == "E")
        type = TransactionType.Expense;
    else
    {
        CatchErrors.BadInput("Type must be I or E");
        Pause();
        return;
    }

    Console.Write("Description: ");
    var description = Console.ReadLine()?.Trim() ?? "";

    if (description.Length == 0)
    {
        CatchErrors.BadInput("Description cannot be empty");
        Pause();
        return;
    }

    Console.Write("Amount: ");
    var amountInput = Console.ReadLine()?.Trim();

    if (!decimal.TryParse(amountInput, out var amount))
    {
        CatchErrors.BadInput("Amount must be a number (example: 12.50)");
        Pause();
        return;
    }

    if (amount <= 0)
    {
        CatchErrors.BadInput("Amount must be greater than 0");
        Pause();
        return;
    }

    var tx = transactionService.Add(type, description, amount);

    Console.WriteLine("Transaction added:");
    Console.WriteLine(tx.Id);
    Pause();
}

//
void RemoveTransaction()
{
    Console.Write("Enter transaction ID: ");
    var input = Console.ReadLine()?.Trim();

    if (!Guid.TryParse(input, out var id))
    {
        CatchErrors.BadInput("Invalid ID format");
        Pause();
        return;
    }

    var success = transactionService.Remove(id);

    if (success)
        Console.WriteLine("Transaction removed.");
    else
        Console.WriteLine("Transaction not found.");

    Pause();
}

void GenerateReport()
{
    Console.Write("From date (yyyy-mm-dd): ");
    var fromInput = Console.ReadLine()?.Trim();

    Console.Write("To date (yyyy-mm-dd): ");
    var toInput = Console.ReadLine()?.Trim();

    if (!DateOnly.TryParse(fromInput, out var fromDate) ||
        !DateOnly.TryParse(toInput, out var toDate))
    {
        CatchErrors.BadInput("Date must be yyyy-mm-dd");
        Pause();
        return;
    }

    var all = storage.LoadRange(fromDate, toDate);

    var incomeTotal = all
        .Where(t => t.Type == TransactionType.Income)
        .Sum(t => t.Amount);

    var expenseTotal = all
        .Where(t => t.Type == TransactionType.Expense)
        .Sum(t => t.Amount);

    var balance = incomeTotal - expenseTotal;

    Console.WriteLine();
    Console.WriteLine("=== Report ===");
    Console.WriteLine($"Period: {fromDate} - {toDate}");
    Console.WriteLine($"Transactions: {all.Count}");
    Console.WriteLine($"Total income:  {incomeTotal}");
    Console.WriteLine($"Total expense: {expenseTotal}");
    Console.WriteLine($"Balance:       {balance}");
    Console.WriteLine();
    Pause();
}
void Pause()
{
    Console.WriteLine("Press any key...");
    Console.ReadKey();
}
