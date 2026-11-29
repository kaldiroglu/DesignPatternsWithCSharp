using dev.kaldiroglu.Decorator.Middleware.Domain;
using dev.kaldiroglu.Decorator.Middleware.Problem;
using Xunit;

namespace dev.kaldiroglu.Decorator.Tests.Middleware;

public class SubclassChainTests
{
    private const string Sku = "SKU-200";

    [Fact(DisplayName = "subclasses: the combination class works")]
    public void TheCombinationWorks()
    {
        var feed = new CachingRetryingLoggingPriceFeed(IClock.Manual(), 3, new CallLog(), TimeSpan.FromSeconds(60));

        feed.FailNext(1);
        feed.QuoteFor(Sku);
        feed.QuoteFor(Sku);

        Assert.Equal(2, feed.CallCount);
    }

    [Fact(DisplayName = "subclasses: the supplier is the top of the hierarchy, so a sealed vendor class cannot take its place")]
    public void TheSupplierIsTheTopOfTheHierarchy()
    {
        Assert.True(typeof(VendorPriceFeed).IsSealed);
        Assert.Equal(typeof(SimulatedRemotePriceFeed), typeof(BasicPriceFeed).BaseType);
    }

    [Fact(DisplayName = "copy-paste and flags hold a field, so both work on the sealed vendor class")]
    public void TheFirstTwoAttemptsWorkOnASealedClass()
    {
        var clock = IClock.Manual();
        var vendor = new VendorPriceFeed();

        new CopyPasteOrderService(vendor, clock, new CallLog()).PriceForOrder(Sku);
        FlaggedPriceFeed.FullyEnabled(vendor, clock, new CallLog(), new Metrics()).QuoteFor(Sku);

        Assert.Equal(2, vendor.CallCount);
    }

    [Fact(DisplayName = "flags: five boolean parameters are the 32 configurations the run prints")]
    public void FlagsRunCountsWhatItPrints()
    {
        var switches = SwitchCount();

        Assert.Equal(32, 1 << switches);
        Assert.Contains($"{switches} booleans = {1 << switches} configurations", Printed.By("Decorator.Demo", "flags"));
    }

    [Fact(DisplayName = "subclasses: one class per concern in every order is 325 for the five concerns")]
    public void SubclassesRunCountsWhatItPrints()
    {
        var concerns = SwitchCount();

        Assert.Equal(4, PermutationsUpTo(2));
        Assert.Equal(15, PermutationsUpTo(3));
        Assert.Equal(64, PermutationsUpTo(4));
        Assert.Equal(325, PermutationsUpTo(concerns));
        Assert.Contains($"covering {concerns} concerns in every order would take {PermutationsUpTo(concerns)} classes",
            Printed.By("Decorator.Demo", "subclasses"));
    }

    /// <summary>The boolean parameters of FlaggedPriceFeed's constructor: one switch per concern.</summary>
    private static int SwitchCount() =>
        typeof(FlaggedPriceFeed).GetConstructors().Single().GetParameters().Count(p => p.ParameterType == typeof(bool));

    /// <summary>Every non-empty selection of n concerns, in every order: the sum over k of n!/(n-k)!.</summary>
    private static int PermutationsUpTo(int n)
    {
        var total = 0;
        for (var k = 1; k <= n; k++)
        {
            var arrangements = 1;
            for (var i = 0; i < k; i++)
            {
                arrangements *= n - i;
            }

            total += arrangements;
        }

        return total;
    }
}
