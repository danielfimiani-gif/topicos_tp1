public class HappyHourDiscount(int startHour, int endHour, decimal percentage) : IDiscountStrategy {
    private readonly int startHour = startHour;
    private readonly int endHour = endHour;
    private readonly decimal percentage = percentage;

    public decimal Apply(decimal currentPrice, IOrder _) {
        int currentHour = DateTime.Now.Hour;

        if (currentHour >= startHour && currentHour <= endHour)
            return currentPrice * (1 - percentage);

        return currentPrice;
    }
}