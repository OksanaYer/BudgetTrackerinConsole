using System;
using System.IO;
using BudgetTracker.Events;

namespace BudgetTracker.Services;

public class LoggerService
{
    private string logFilePath;

    public LoggerService(string logsDir)
    {
        logFilePath = Path.Combine(logsDir, "transactions.log");
    }

    public void OnTransactionAdded(object? sender, TransactionAddedEventArgs e)
    {
        var tx = e.Transaction;

        string line =
            $"{tx.Timestamp:yyyy-MM-dd HH:mm:ss} | " +
            $"ADDED | " +
            $"{tx.Type} | " +
            $"{tx.Amount} | " +
            $"{tx.Description} | " +
            $"{tx.Id}";

        File.AppendAllText(logFilePath, line + Environment.NewLine);
    }

    public void OnTransactionRemoved(object? sender, TransactionRemovedEventArgs e)
    {
        string line =
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
            $"REMOVED | " +
            $"{e.Id}";

        File.AppendAllText(logFilePath, line + Environment.NewLine);
    }
}
