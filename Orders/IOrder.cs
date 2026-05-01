public interface IOrder {
    Guid Id { get; }
    OrderState State { get; }
    event EventHandler<OrderReadyEventArgs> OrderReady;

    decimal GetBasePrice();
    string GetDescription();
    void MarkAsInPreparation();
    void MarkAsReady();
    void MarkAsDelivered();
    int GetItemCount();
}