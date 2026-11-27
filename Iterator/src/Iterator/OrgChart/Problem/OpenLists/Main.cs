using dev.kaldiroglu.Iterator.OrgChart.Domain;

namespace dev.kaldiroglu.Iterator.OrgChart.Problem.OpenLists;

/// <summary>
/// Stage one: the department gives out its internal lists, so a caller can change them.
/// </summary>
/// <remarks>
/// Run it with
/// <c>dotnet run --project src/Iterator.Demo -- orgchart-problem-stage-one</c>.
/// </remarks>
public static class Main
{
    public static void Run()
    {
        var ali = new Employee("Ali", "sales");
        var open = new OpenDepartment("Sales")
            .Add(new Employee("Deniz", "head of sales")).Add(ali);
        open.Members.Remove(ali);
        Console.WriteLine("Stage one: a caller removed Ali from the real list. Payroll: "
            + Show(new PayrollRun().Payslips(open)));
    }

    /// <summary>Prints a list as <c>[a, b, c]</c>.</summary>
    private static string Show(IEnumerable<string> items) => "[" + string.Join(", ", items) + "]";
}
