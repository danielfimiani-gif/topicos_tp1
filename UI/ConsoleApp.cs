public class ConsoleApp {
    private readonly Employee employee;

    public ConsoleApp() {
        employee = new Employee("Roberto", "Barista");
    }


    public void Run() {
        Console.Clear();
        Console.WriteLine("=== Cafetería Patrones de Diseño - Daniel Fimiani ===");
        Console.WriteLine("");

        string clientName = RequestName();
        Customer customer = new Customer(clientName);

        while (true) {
            IOrder order = BuildOrder(clientName);

            Console.Clear();
            PrintHeader(clientName);
            Console.WriteLine($"Pedido: {order.GetDescription()}");
            Console.WriteLine($"Precio base: ${order.GetBasePrice():N2}");
            Console.WriteLine("");

            List<IDiscountStrategy> discounts = ChooseDiscounts(order);

            decimal finalPrice = PricingService.CalculateFinalPrice(order, discounts);
            Console.WriteLine("");
            Console.WriteLine($"El precio de tu pedido es de : ${finalPrice:N2} pesos");
            Console.WriteLine("");

            ProcessOrder(order, customer);

            Console.WriteLine("");
            if (!AskYesNo("¿Desea cargar otro pedido?")) break;
        }

        Console.WriteLine("");
        Console.WriteLine("¡Gracias por usar el sistema!");
    }

    private static void PrintHeader(string clientName) {
        Console.WriteLine($"=== Atendiendo a {clientName} ===");
        Console.WriteLine("");
    }

    private static string RequestName() {
        string? input;
        do {
            Console.WriteLine("Bienvenido, ¿Ingresa el nombre del cliente?");
            input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input)) {
                Console.WriteLine("Por favor, ingresa un nombre válido.");
            }
        } while (string.IsNullOrWhiteSpace(input));

        return input;
    }

    private static IOrder BuildOrder(string clientName) {
        List<IOrder> items = [];

        while (true) {
            Console.Clear();
            PrintHeader(clientName);

            if (items.Count > 0) {
                Console.WriteLine("Ya pediste:");
                foreach (IOrder i in items) {
                    Console.WriteLine($"  - {i.GetDescription()}");
                }
                Console.WriteLine("");
            }

            Console.WriteLine("=== Menú ===");
            Console.WriteLine("  1) Café             ($1500)");
            Console.WriteLine("  2) Té               ($1200)");
            Console.WriteLine("  3) Torta            ($2500)");
            Console.WriteLine("  4) Sanguche         ($3000)");
            Console.WriteLine("  5) Jugo             ($1800)");
            Console.WriteLine("  6) Combo desayuno   ($4500)");
            Console.WriteLine("  7) Como Merienda    ($3700)");
            if (items.Count > 0) {
                Console.WriteLine("  0) Listo, finalizar pedido");
            }
            Console.Write("> ");

            if (!int.TryParse(Console.ReadLine(), out int choice)) {
                Console.WriteLine("Opción inválida, ingresá un número.");
                Thread.Sleep(800);
                continue;
            }

            IOrder? selected = null;
            switch (choice) {
                case 0:
                    if (items.Count == 0) {
                        Console.WriteLine("Tenés que agregar al menos un item.");
                        Thread.Sleep(800);
                        continue;
                    }
                    if (items.Count == 1) return items[0];
                    ComboOrder customCombo = new ComboOrder("Orden Custom");
                    foreach (IOrder item in items) {
                        customCombo.AddOrder(item);
                    }
                    return customCombo;
                case 1: selected = OrderFactory.CreateCoffee(); break;
                case 2: selected = OrderFactory.CreateTea(); break;
                case 3: selected = OrderFactory.CreateCake(); break;
                case 4: selected = OrderFactory.CreateSandwich(); break;
                case 5: selected = OrderFactory.CreateJuice(); break;
                case 6: selected = OrderFactory.CreateBreakfastCombo(); break;
                case 7: selected = OrderFactory.CreateAfternoonCombo(); break;
                default:
                    Console.WriteLine("Opción fuera de rango, probá de nuevo.");
                    Thread.Sleep(800);
                    continue;
            }

            items.Add(selected);
        }
    }

    private static List<IDiscountStrategy> ChooseDiscounts(IOrder order) {
        List<IDiscountStrategy> discounts = new List<IDiscountStrategy>();

        Console.WriteLine("=== Descuentos ===");

        discounts.Add(new VolumeDiscount(3, 0.10m));
        discounts.Add(new HappyHourDiscount(19, 20, 0.10m));

        if (AskYesNo("¿El cliente es socio?")) {
            discounts.Add(new MembershipDiscount(0.15m));
        }

        return discounts;
    }

    private static bool AskYesNo(string question) {
        while (true) {
            Console.Write($"{question} (s/n): ");
            string? input = Console.ReadLine()?.Trim().ToLower();
            if (input == "s" || input == "si") return true;
            if (input == "n" || input == "no") return false;
            Console.WriteLine("Entrada inválida. Ingresá 's' o 'n'.");
        }
    }

    private void ProcessOrder(IOrder order, Customer customer) {
        order.OrderReady += customer.OnOrderReady;
        order.OrderReady += employee.OnOrderReady;
        string orderId = order.Id.ToString()[..8];

        order.MarkAsInPreparation();
        Console.WriteLine($"El pedido {orderId} se está preparando");

        Thread.Sleep(1500);
        order.MarkAsReady();
        Console.WriteLine($"El pedido {orderId} ya se preparó, notificaiones enviadas..");

        Console.WriteLine("");

        Thread.Sleep(1500);
        order.MarkAsDelivered();
        Console.WriteLine($"El pedido {orderId} ya fué entregado!");

        Console.WriteLine($"¡Gracias por tu compra!");
    }
}