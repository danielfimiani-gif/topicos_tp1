public interface IDiscountStrategy {
    decimal Apply(decimal currentPrice, IOrder order);
}