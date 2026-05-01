public static class OrderFactory {
    public static IOrder CreateCoffee() => new SimpleOrder("Café", 1500m);
    public static IOrder CreateTea() => new SimpleOrder("Té", 1200m);
    public static IOrder CreateCake() => new SimpleOrder("Torta", 2500m);
    public static IOrder CreateSandwich() => new SimpleOrder("Sánguche", 3000m);
    public static IOrder CreateJuice() => new SimpleOrder("Jugo", 1800m);

    public static IOrder CreateBreakfastCombo() {
        var combo = new ComboOrder("Combo Desayuno");
        combo.AddOrder(CreateCoffee());
        combo.AddOrder(CreateSandwich());
        return combo;
    }

    public static IOrder CreateAfternoonCombo() {
        var combo = new ComboOrder("Combo Merienda");
        combo.AddOrder(CreateTea());
        combo.AddOrder(CreateCake());
        return combo;
    }
}