public class VolumeDiscount(int itemCount, decimal percentage) : IDiscountStrategy {
    private readonly int threshold = itemCount;
    private readonly decimal percentage = percentage;

    public decimal Apply(decimal currentPrice, IOrder order) {
        if (order.GetItemCount() >= threshold)
            return currentPrice * (1 - percentage);

        return currentPrice;
    }
}