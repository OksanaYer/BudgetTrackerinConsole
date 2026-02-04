using System;
using BudgetTracker.Models;

namespace BudgetTracker.Events;

public sealed class TransactionAddedEventArgs : EventArgs
{
    public TransactionAddedEventArgs(Transaction transaction)
    {
        Transaction = transaction;
    }

    public Transaction Transaction { get; }
}
