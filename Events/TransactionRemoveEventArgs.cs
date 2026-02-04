using System;

namespace BudgetTracker.Events;

public sealed class TransactionRemovedEventArgs : EventArgs
{
    public TransactionRemovedEventArgs(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; }
}
