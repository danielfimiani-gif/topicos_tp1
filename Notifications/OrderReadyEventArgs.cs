public class OrderReadyEventArgs(Guid orderId, string description, DateTime timestamp) : EventArgs {
    public Guid OrderId { get; private set; } = orderId;
    public string Description { get; private set; } = description;
    public DateTime Timestamp { get; private set; } = timestamp;
}