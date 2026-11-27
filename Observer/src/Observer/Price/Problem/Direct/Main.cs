using dev.kaldiroglu.Observer.Price.Problem.Common;
namespace dev.kaldiroglu.Observer.Price.Problem.Direct;

/// <summary>
/// Stage one: the feed calls every screen. Every price is seen, and the feed knows every
/// screen by class.
/// </summary>
/// <remarks>
/// Run it with
/// <c>dotnet run --project src/Observer.Demo -- price-problem-stage-one</c>.
/// </remarks>
public static class Main
{
    public static void Run()
    {
        var chart = new Chart();
        var alert = new PriceAlert(105);
        var ticker = new Ticker();
        var direct = new DirectPriceFeed(chart, ticker, alert);
        foreach (int price in new[] { 102, 106, 100, 103 })
        {
            direct.SetPrice(price);
            Console.WriteLine("Stage one, the feed calls every screen:\nchart " + Show(chart.Points)
                    + "\nticker shows " + ticker.Shown + "\nalert fired: " + Show(alert.Fired) + "\n");
        }
    }

    /// <summary>Prints a list as <c>[a, b, c]</c>.</summary>
    private static string Show(IEnumerable<int> items) => "[" + string.Join(", ", items) + "]";

    /// <summary>Prints a <c>bool</c> as <c>true</c> or <c>false</c>.</summary>
    private static string Show(bool value) => value ? "true" : "false";
}
