namespace dev.kaldiroglu.Iterator.OrgChart.Problem.Callback;

/// <summary>
/// HR compares two charts. A callback walks one chart at a time, so the report copies both
/// charts first.
/// </summary>
/// <remarks>
/// Run it with
/// <c>dotnet run --project src/Iterator.Demo -- orgchart-problem-change-report</c>.
/// </remarks>
public static class ChangeReportMain
{
    public static void Run()
    {
        var before = SampleCompany.Build("Deniz");
        // three people are new after the reorganization
        var after = SampleCompany.Build("Zeynep", "Burak", "Ece");
        var report = new ChangeReport();
        Console.WriteLine("First change: "
            + (report.FirstDifference(before, after) ?? "none"));
        Console.WriteLine("All changes:");
        foreach (string change in report.AllDifferences(before, after))
        {
            Console.WriteLine("  " + change);
        }
        Console.WriteLine("A callback walks one chart at a time,"
            + " so the report first copied both charts whole.");
    }
}
