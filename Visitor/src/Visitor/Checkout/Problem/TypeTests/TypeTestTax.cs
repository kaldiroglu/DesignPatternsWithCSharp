using dev.kaldiroglu.Visitor.Checkout.Problem.Common;

namespace dev.kaldiroglu.Visitor.Checkout.Problem.TypeTests;

/// <summary>
/// Stage three: one class for the tax, which tests the type of each item.
/// <para>
/// Each branch calls a private method that knows one kind of item.
/// </para>
/// <para>
/// Correct for every item the shop sold when it was written. The last branch charges the
/// standard rate, so an item kind added later is taxed without any error — a gift card is
/// charged 20 percent, and nothing tells the developer that a branch is missing.
/// </para>
/// </summary>
public sealed class TypeTestTax
{
    public int TaxOf(IItem item)
    {
        if (item is Book book)
        {
            return TaxOfBook(book);
        }
        else if (item is Food food)
        {
            return TaxOfFood(food);
        }
        else if (item is Electronics electronics)
        {
            return TaxOfElectronics(electronics);
        }
        else
        {
            return StandardTax(item);
        }
    }

    private static int TaxOfBook(Book book) => book.Price * Rates.BookTax / 100;

    private static int TaxOfFood(Food food) => food.Price * Rates.FoodTax / 100;

    private static int TaxOfElectronics(Electronics electronics) =>
        electronics.Price * Rates.ElectronicsTax / 100;

    private static int StandardTax(IItem item) => item.Price * Rates.StandardTax / 100;

    public int Total(IReadOnlyList<IItem> cart) => cart.Sum(TaxOf);
}
