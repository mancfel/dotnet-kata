//Refactor this code to improve readability, maintainability, testability, and separation of concerns.
//Consider breaking down the Process method into smaller methods, improving variable naming, and handling potential exceptions more gracefully.
//Additionally, consider using a more structured approach for logging and external service communication.
//The goal is to make the code easier to understand, maintainable and testable while preserving its functionality.
//Note: The code is intentionally left with some issues to provide an opportunity for refactoring.
//Focus on improving the structure and clarity of the code while ensuring it remains functional.
//Remember to keep the refactored code clean and well-organized, following best practices for software design and development.

internal class Program
{
    private static int _orderSequence;

    static void Main(string[] args)
    {
        var order = new Dictionary<string, object>
        {
            ["customerEmail"] = "customer@example.com",
            ["country"] = "IT",
            ["items"] = new List<Dictionary<string, object>>
            {
                new() { ["price"] = 10.0m, ["qty"] = 2 },
                new() { ["price"] = 5.0m,  ["qty"] = 1 },
            }
        };

        var result = Process(order);

        Console.WriteLine(result);
    }

    /// <summary>
    /// Processes an order by calculating the total amount, including applicable tax and discounts, and submits the
    /// order to an external service.
    /// </summary>
    /// <remarks>The method logs the start and completion of order processing, as well as any
    /// submission failures, to a local log file. Tax rates are determined by the 'country' value, with defaults for
    /// the US, Germany, and Italy. Discounts are applied based on the subtotal before tax. If the order submission
    /// to the external service fails, the method still returns a result but logs the failure.</remarks>
    /// <param name="order">A dictionary containing order details. Must include an 'items' entry with a list of item dictionaries (each
    /// specifying 'price' and 'qty'), a 'customerEmail' entry with the customer's email address, and optionally a
    /// 'country' entry to determine the tax rate.</param>
    /// <returns>A string indicating the result of the order processing. The string includes the generated order ID and the
    /// total amount calculated for the order.</returns>
    public static string Process(Dictionary<string, object> order)
    {
        File.AppendAllText("app.log", $"[{DateTime.Now}] Starting order processing...\n");

        //Get order properties
        var items = (List<Dictionary<string, object>>)order["items"];
        var email = order["customerEmail"].ToString();

        //Calculate subtotal
        decimal subtotal = 0;
        foreach (var item in items)
        {
            var price = Convert.ToDecimal(item["price"]);
            var qty = Convert.ToInt32(item["qty"]);
            subtotal += price * qty;
        }

        //Calculate tax based on country
        var country = order.ContainsKey("country") ? order["country"]?.ToString() : "US";
        decimal taxRate = 0.22m;
        if (country == "US") taxRate = 0.07m;
        else if (country == "DE") taxRate = 0.19m;
        else if (country == "IT") taxRate = 0.22m;

        var tax = subtotal * taxRate;

        //Calculate discounts based on subtotal
        decimal discount = 0;
        if (subtotal > 100) discount = subtotal * 0.10m;
        if (subtotal > 200) discount = subtotal * 0.15m;

        //Calculate total price
        var total = subtotal + tax - discount;

        _orderSequence++;
        var orderId = $"ORD-{_orderSequence}";

        try
        {
            var client = new HttpClient();
            client.PostAsync("https://example.com/api/orders", new StringContent($"{{\"orderId\": {orderId}, \"customerEmail\": {email}, \"total\": {total}}}"));
        }
        catch
        {
            File.AppendAllText("app.log", "Order submission failed.\n");
        }

        File.AppendAllText("app.log", $"[{DateTime.Now}] Completed order {orderId}\n");

        return $"OK: {orderId} total={total}";
    }
}
