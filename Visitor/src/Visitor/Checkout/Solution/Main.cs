namespace dev.kaldiroglu.Visitor.Checkout.Solution;

/// <summary>
/// Runs one cart through the visitors: its tax, its shipping and its receipt.
/// <para>
/// The cart: a book for 40, food for 100, electronics for 500 and a gift card for 100.
/// </para>
/// </summary>
/// <remarks>
/// Run it with
/// <c>dotnet run --project src/Visitor.Demo -- checkout</c>.
/// </remarks>
public static class Main
{
    public static void Run()
    {
        var checkout = new Checkout(
        [
            new Book("Novel", 40),
            new Food("Coffee", 100),
            new Electronics("Headphones", 500),
            new GiftCard("Gift card", 100)
        ]);
        Console.WriteLine("Visitors: tax " + checkout.Total(new TaxVisitor())
                + ", shipping " + checkout.Total(new ShippingVisitor()));

        Console.WriteLine("Receipt");
        foreach (var line in checkout.Lines(new ReceiptLineVisitor()))
        {
            Console.WriteLine("  " + line);
        }
    }
}
