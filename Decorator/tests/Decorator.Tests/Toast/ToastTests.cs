using dev.kaldiroglu.Decorator.Toast.Problem;
using dev.kaldiroglu.Decorator.Toast.Solution;
using Xunit;

namespace dev.kaldiroglu.Decorator.Tests.Toast;

/// <summary>
/// The Ayvalik toast shop, in both designs. Every figure is asserted here.
/// </summary>
public class ToastTests
{
    private static IToastable Full() =>
        new Salad(new Ketchup(new Tomato(new Sausage(new Cheese(new ToastBread())))));

    [Fact(DisplayName = "the naive menu prices each combination as a welded number")]
    public void TheNaiveMenu()
    {
        Assert.Equal(8, new CheeseToast().CalculatePrice());
        Assert.Equal(8, new SausageToast().CalculatePrice());
        Assert.Equal(11, new CheeseSausageToast().CalculatePrice()); // 8 + 8 - 5, a guess
    }

    [Fact(DisplayName = "a class per combination: 2^5 - 1 = 31 for five toppings")]
    public void TheCombinatorialCount()
    {
        // The toppings are counted from the Solution namespace: one class each. Each is
        // independently on or off, so the non-empty selections number 2^n - 1.
        var toppings = Census.ConcreteSubtypes("dev.kaldiroglu.Decorator.Toast.Solution", typeof(Topping)).Count;
        var combinations = (1 << toppings) - 1;
        var items = Census.ConcreteSubtypes("dev.kaldiroglu.Decorator.Toast.Problem", typeof(IToast)).Count;

        Assert.Equal(5, toppings);
        Assert.Equal(31, combinations);

        var printed = Printed.By("Decorator.Demo", "toast-problem-combinations");
        Assert.Contains($"With {toppings} toppings, a class per combination is 2^{toppings} - 1 = {combinations} classes.",
            printed);
        Assert.Contains($"This namespace has {items},", printed);
        Assert.Contains("self-check: prices as expected", printed);
    }

    [Fact(DisplayName = "five topping classes price every combination")]
    public void TheDecoratedToast()
    {
        Assert.Equal(5, new ToastBread().CalculatePrice());
        Assert.Equal(16, Full().CalculatePrice());
        Assert.Equal(5, Full().GetToppings().Count);
    }

    [Fact(DisplayName = "the same topping twice — one line, and no class for it anywhere")]
    public void TheSameToppingTwice() =>
        Assert.Equal(11, new Cheese(new Cheese(new ToastBread())).CalculatePrice());

    [Fact(DisplayName = "a decorator that multiplies: where it sits changes the bill")]
    public void PromotionPosition()
    {
        var discountOutside = new Promotion(Full(), "student discount", 25);
        var discountInside = new Salad(new Ketchup(new Tomato(new Sausage(
            new Cheese(new Promotion(new ToastBread(), "student discount", 25))))));

        Assert.Equal(12, discountOutside.CalculatePrice()); // 25% off everything
        Assert.Equal(14, discountInside.CalculatePrice());  // 25% off the bread only
        Assert.NotEqual(discountOutside.CalculatePrice(), discountInside.CalculatePrice());
    }

    [Fact(DisplayName = "a promotion is not a topping, so it adds none")]
    public void APromotionIsNotATopping() =>
        Assert.Equal(5, new Promotion(Full(), "student discount", 25).GetToppings().Count);

    [Fact(DisplayName = "a topping must be added to something")]
    public void NullComponentIsRejected() =>
        Assert.Throws<ArgumentNullException>(() => new Cheese(null!));
}
