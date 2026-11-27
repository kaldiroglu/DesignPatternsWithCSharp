using System.Reflection;
using Xunit;
using Methods = global::dev.kaldiroglu.Visitor.Checkout.Problem.Methods;
using C = global::dev.kaldiroglu.Visitor.Checkout.Problem.Common;
using Overloads = global::dev.kaldiroglu.Visitor.Checkout.Problem.Overloads;
using TypeTests = global::dev.kaldiroglu.Visitor.Checkout.Problem.TypeTests;

namespace dev.kaldiroglu.Visitor.Tests.Checkout;

/// <summary>
/// The three designs of Part 1: each item computes its own tax, one class with an overload
/// per kind, and one class with type tests.
/// </summary>
public class ProblemTests
{
    private const string Source = "Checkout/Problem/TypeTests/";

    /// <summary>A book for 40, food for 100 and electronics for 500.</summary>
    internal static List<C.IItem> ThreeItems() =>
    [
        new C.Book("Novel", 40), new C.Food("Coffee", 100), new C.Electronics("Headphones", 500)
    ];

    /// <summary>The same cart, and a gift card for 100.</summary>
    internal static List<C.IItem> WithGiftCard() => [.. ThreeItems(), new C.GiftCard("Gift card", 100)];

    [Fact]
    public void TheRates()
    {
        Assert.Equal(5, C.Rates.BookTax);
        Assert.Equal(1, C.Rates.FoodTax);
        Assert.Equal(20, C.Rates.ElectronicsTax);
        Assert.Equal(20, C.Rates.StandardTax);
    }

    [Fact]
    public void EachItemComputesItsOwnTax()
    {
        var book = new Methods.Book("Novel", 40);
        var food = new Methods.Food("Coffee", 100);
        var electronics = new Methods.Electronics("Headphones", 500);

        Assert.Equal(2, book.Tax());
        Assert.Equal(1, food.Tax());
        Assert.Equal(100, electronics.Tax());
        Assert.Equal(103, book.Tax() + food.Tax() + electronics.Tax());
        Assert.Equal(50, book.ShippingCost() + food.ShippingCost() + electronics.ShippingCost());
        Assert.Equal("Novel 40 (tax 2)", book.ReceiptLine());
    }

    [Fact]
    public void EveryOperationOnEveryItem()
    {
        // Property getters (Name, Price) are special-name methods; the operations are not.
        var operations = typeof(Methods.IItem)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .Select(m => m.Name)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal(["ReceiptLine", "ShippingCost", "Tax"], operations);
    }

    [Fact]
    public void OverloadsChargeTheStandardRate()
    {
        var tax = new Overloads.OverloadedTax();

        Assert.Equal(128, tax.Total(ThreeItems()));
        // Called with the exact static type, each overload is correct. The loop never does that.
        Assert.Equal(2, tax.TaxOf(new C.Book("Novel", 40)));
        Assert.Equal(1, tax.TaxOf(new C.Food("Coffee", 100)));
        C.IItem book = new C.Book("Novel", 40);
        Assert.Equal(8, tax.TaxOf(book)); // a book held as an IItem is taxed at 20 percent
    }

    [Fact]
    public void TypeTestsAreCorrectForKnownItems()
    {
        Assert.Equal(103, new TypeTests.TypeTestTax().Total(ThreeItems()));
        Assert.Equal(50, new TypeTests.TypeTestShipping().Total(ThreeItems()));
    }

    [Fact]
    public void TheGiftCardFallsIntoTheElse()
    {
        var tax = new TypeTests.TypeTestTax();

        Assert.Equal([2, 1, 100, 20], WithGiftCard().Select(tax.TaxOf).ToList());
        Assert.Equal(123, tax.Total(WithGiftCard()));
        Assert.Equal(60, new TypeTests.TypeTestShipping().Total(WithGiftCard()));
    }

    [Fact]
    public void TheItemIsNotSealed()
    {
        // A C# interface can never be sealed, so the check here is that IItem is an interface any class may implement.
        Assert.True(typeof(C.IItem).IsInterface);
        Assert.False(typeof(C.IItem).IsSealed);

        // The type test is "item is Book".
        var code = Printed.WithoutStrings(Printed.CodeOf(Source + "TypeTestTax.cs"));
        Assert.Equal(3, Printed.CountOf(code, @"\bis\s+[A-Z]"));
        Assert.Matches(@"else\s*\{", code);
    }

    [Fact]
    public void EachBranchCallsAPrivateMethod()
    {
        var flags = BindingFlags.NonPublic | BindingFlags.Static;
        foreach (var (name, type) in new[]
                 {
                     ("TaxOfBook", typeof(C.Book)), ("TaxOfFood", typeof(C.Food)),
                     ("TaxOfElectronics", typeof(C.Electronics)), ("StandardTax", typeof(C.IItem))
                 })
        {
            var method = typeof(TypeTests.TypeTestTax).GetMethod(name, flags, [type]);
            Assert.NotNull(method);
            Assert.True(method!.IsPrivate, name);
        }

        var code = Printed.CodeOf(Source + "TypeTestTax.cs");
        foreach (var call in new[] { "return TaxOfBook(book);", "return TaxOfFood(food);",
                     "return TaxOfElectronics(electronics);", "return StandardTax(item);" })
        {
            Assert.Contains(call, code);
        }
    }

    [Fact]
    public void StageOneMainOutput()
    {
        Assert.Equal(
        [
            "Novel 40 (tax 2)", "Coffee 100 (tax 1)", "Headphones 500 (tax 100)",
            "Tax 103, shipping 50",
            "Three operations, written in each of the three item classes."
        ], Printed.By(Methods.Main.Run));
    }

    [Fact]
    public void StageTwoMainOutput()
    {
        Assert.Equal(
        [
            "Each item held as its own type, so TaxOf(Book), TaxOf(Food) and TaxOf(Electronics) are called:",
            "  Novel       40  tax   2",
            "  Coffee     100  tax   1",
            "  Headphones 500  tax 100",
            "  total tax 103",
            "Each item held as an IItem, as in the cart, so TaxOf(IItem) is called:",
            "  Novel       40  tax   8",
            "  Coffee     100  tax  20",
            "  Headphones 500  tax 100",
            "  total tax 128"
        ], Printed.By(Overloads.Main.Run));
    }

    [Fact]
    public void StageThreeMainOutput()
    {
        Assert.Equal(["Stage three, type tests: tax 103, shipping 50"], Printed.By(TypeTests.Main.Run));
    }

    [Fact]
    public void GiftCardMainOutput()
    {
        Assert.Equal(
        [
            "A gift card for 100 is added. It has no tax and is not shipped.",
            "Stage three, type tests: tax 123, shipping 60 (the else branch charges the standard rates)"
        ], Printed.By(TypeTests.GiftCardMain.Run));
    }
}
