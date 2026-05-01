public class SimpleOrder(string name, decimal basePrice) : OrderBase {
    public string Name { get; private set; } = name;
    public decimal BasePrice { get; private set; } = basePrice;

    public override decimal GetBasePrice() {
        return BasePrice;
    }

    public override string GetDescription() {
        return Name;
    }

    public override int GetItemCount() => 1;
}
