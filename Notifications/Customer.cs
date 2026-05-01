public class Customer(string name) {
    private readonly string name = name;

    public void OnOrderReady(object? sender, OrderReadyEventArgs e) {
        Console.WriteLine($"[Cliente {name}] Tu Orden : '{e.Description}' se completó a las : {e.Timestamp:HH:mm:ss}.");
    }
}