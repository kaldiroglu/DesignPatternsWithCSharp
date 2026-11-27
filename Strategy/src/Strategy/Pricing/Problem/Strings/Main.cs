using dev.kaldiroglu.Strategy.Pricing.Problem.Common;
namespace dev.kaldiroglu.Strategy.Pricing.Problem.Strings;

/// <summary>Stage one: the campaign arrives as a string, and a typo fails only at run time.</summary>
/// <remarks>
/// Run it with
/// <c>dotnet run --project src/Strategy.Demo -- pricing-problem-stage-one</c>.
/// </remarks>
public static class Main
{
    public static void Run()
    {
        var basket = SampleBasket.Build();
        var switching = new SwitchingCheckout();
        Console.WriteLine("Stage one, a switch on a string:");
        foreach (var campaign in new[] { "NONE", "STUDENT", "BLACKFRIDAY", "BUY2GET1" })
        {
            Console.WriteLine("  " + switching.Ring(basket, campaign));
        }
        try
        {
            switching.Ring(basket, "BLACK_FRIDAY");
        }
        catch (ArgumentException e)
        {
            // .NET adds " (Parameter 'campaign')" to the message; it is cut off here.
            Console.WriteLine("  A typo compiles and fails at run time: " + e.Message.Split(" (")[0]);
        }
    }
}
