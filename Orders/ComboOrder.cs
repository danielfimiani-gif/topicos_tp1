public class ComboOrder(string name) : OrderBase {
    public string Name { get; } = name;
    private readonly List<IOrder> orders = new List<IOrder>();

    public override decimal GetBasePrice() {
        return orders.Sum(o => o.GetBasePrice());
    }

    public override string GetDescription() {
        return $"{Name} ({string.Join(" + ", orders.Select(o => o.GetDescription()))})";
    }

    public override int GetItemCount() {
        return orders.Sum(o => o.GetItemCount());
    }

    public void AddOrder(IOrder order) {
        orders.Add(order);
    }
}