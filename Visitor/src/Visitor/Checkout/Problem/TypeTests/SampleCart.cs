using dev.kaldiroglu.Visitor.Checkout.Problem.Common;

namespace dev.kaldiroglu.Visitor.Checkout.Problem.TypeTests;

/// <summary>
/// The cart that stage three runs on: a book for 40, food for 100 and electronics
/// for 500. Each call returns a new list, so a caller can add a gift card to it.
/// </summary>
internal static class SampleCart
{
    internal static List<IItem> ThreeItems() =>
        [new Book("Novel", 40), new Food("Coffee", 100), new Electronics("Headphones", 500)];
}
