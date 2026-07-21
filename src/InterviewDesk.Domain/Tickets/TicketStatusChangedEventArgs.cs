namespace InterviewDesk.Domain.Tickets;

public sealed class TicketStatusChangedEventArgs : EventArgs
{
    internal TicketStatusChangedEventArgs(TicketStatusChange change)
    {
        Change = change;
    }

    public TicketStatusChange Change { get; }
}
