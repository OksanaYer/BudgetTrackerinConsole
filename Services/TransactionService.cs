using System;
using BudgetTracker.Events;
using BudgetTracker.Models;

namespace BudgetTracker.Services;

public class TransactionService
{
    private StorageService storage;

    public event EventHandler<TransactionAddedEventArgs>? TransactionAdded;
    public event EventHandler<TransactionRemovedEventArgs>? TransactionRemoved;

    public TransactionService(StorageService storageService)
    {
        storage = storageService;
    }

    public Transaction Add(TransactionType type, string description, decimal amount)
    {
        var now = DateTime.Now;

        var tx = new Transaction
        {
            Id = Guid.NewGuid(),
            Timestamp = now,
            Type = type,
            Description = description,
            Amount = amount,
            Date = DateOnly.FromDateTime(now)
        };

        storage.AppendTransaction(tx);

        OnTransactionAdded(tx);

        return tx;
    }

    public bool Remove(Guid id)
    {
        var removed = storage.RemoveById(id);

        if (removed)
        {
            OnTransactionRemoved(id);
        }

        return removed;
    }

    protected void OnTransactionAdded(Transaction tx)
    {
        TransactionAdded?.Invoke(this, new TransactionAddedEventArgs(tx));
    }

    protected void OnTransactionRemoved(Guid id)
    {
        TransactionRemoved?.Invoke(this, new TransactionRemovedEventArgs(id));
    }
}
