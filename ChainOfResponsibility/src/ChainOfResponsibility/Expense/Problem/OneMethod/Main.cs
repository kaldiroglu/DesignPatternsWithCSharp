namespace dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.OneMethod;

using dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.Common;

/// <summary>Stage one: one method decides who approves each of the six expenses.</summary>
/// <remarks>
/// Run it with
/// <c>dotnet run --project src/ChainOfResponsibility.Demo -- expense-problem-stage-one</c>.
/// </remarks>
public static class Main
{
    public static void Run()
    {
        ApprovalService service = new ApprovalService();
        foreach (Expense expense in SampleExpenses.All())
        {
            Console.WriteLine(SampleExpenses.Header(expense));
            Console.WriteLine("  stage one:   " + service.Approve(expense));
        }
    }
}
