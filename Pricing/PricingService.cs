public static class PricingService {
    public static decimal CalculateFinalPrice(IOrder order, IEnumerable<IDiscountStrategy> discounts) {
        return discounts.Aggregate(
            order.GetBasePrice(),
            (price, discount) => discount.Apply(price, order)
        );
    }
}