public class MembershipDiscount(decimal percentage) : IDiscountStrategy {
    private readonly decimal percentage = percentage;

    public decimal Apply(decimal currentPrice, IOrder order) {
        return currentPrice * (1 - percentage);
    }
}