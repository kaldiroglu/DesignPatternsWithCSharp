namespace dev.kaldiroglu.Visitor.Checkout.Solution;

/// <summary>
/// Runs one cart through stage two, stage three, the visitors and the switch over records.
/// <para>
/// The cart: a book for 40, food for 100, electronics for 500 — then a gift card for 100.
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
        List<Problem.Common.IItem> three =
        [
            new Problem.Common.Book("Novel", 40),
            new Problem.Common.Food("Coffee", 100),
            new Problem.Common.Electronics("Headphones", 500)
        ];
        List<Problem.Common.IItem> four = new(three) { new Problem.Common.GiftCard("Gift card", 100) };

        Console.WriteLine("Three items, correct tax 103");
        Console.WriteLine("  overloads:  tax " + new Problem.Overloads.OverloadedTax().Total(three));
        Console.WriteLine("  type tests: tax " + new Problem.TypeTests.TypeTestTax().Total(three));

        Console.WriteLine("A gift card is added, correct tax 103, correct shipping 50");
        Console.WriteLine("  type tests: tax " + new Problem.TypeTests.TypeTestTax().Total(four)
                + ", shipping " + new Problem.TypeTests.TypeTestShipping().Total(four));

        var checkout = new Checkout(
        [
            new Book("Novel", 40),
            new Food("Coffee", 100),
            new Electronics("Headphones", 500),
            new GiftCard("Gift card", 100)
        ]);
        Console.WriteLine("  visitors:   tax " + checkout.Total(new TaxVisitor())
                + ", shipping " + checkout.Total(new ShippingVisitor()));

        List<Modern.IItem> records =
        [
            new Modern.Book("Novel", 40),
            new Modern.Food("Coffee", 100),
            new Modern.Electronics("Headphones", 500),
            new Modern.GiftCard("Gift card", 100)
        ];
        Console.WriteLine("  switch:     tax " + Modern.Tax.Total(records));

        Console.WriteLine("Receipt");
        foreach (var line in checkout.Lines(new ReceiptLineVisitor()))
        {
            Console.WriteLine("  " + line);
        }
    }
}
