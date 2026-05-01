public class Employee(string name, string role) {
    private readonly string name = name;
    private readonly string role = role;

    public void OnOrderReady(object? sender, OrderReadyEventArgs e) {
        string orderId = e.OrderId.ToString()[..8];
        Console.WriteLine($"[{role} {name}] Orden #{orderId} '{e.Description}' está lista para entregar.");
    }
}