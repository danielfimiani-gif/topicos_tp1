public abstract class OrderBase : IOrder {
    public Guid Id { get; private set; }

    public OrderState State { get; private set; }

    public event EventHandler<OrderReadyEventArgs>? OrderReady;

    public OrderBase() {
        this.Id = Guid.NewGuid();
        this.State = OrderState.Pending;
    }

    public abstract decimal GetBasePrice();

    public abstract string GetDescription();
    public abstract int GetItemCount();

    public void MarkAsDelivered() {
        if (State != OrderState.Ready)
            throw new InvalidOperationException();

        State = OrderState.Delivered;
    }

    public void MarkAsInPreparation() {
        if (State != OrderState.Pending)
            throw new InvalidOperationException();

        State = OrderState.InPreparation;
    }

    public void MarkAsReady() {
        if (State != OrderState.InPreparation)
            throw new InvalidOperationException();

        State = OrderState.Ready;
        OnOrderReady();
    }

    protected void OnOrderReady() {
        OrderReady?.Invoke(this, new OrderReadyEventArgs(Id, GetDescription(), DateTime.Now));
    }
}