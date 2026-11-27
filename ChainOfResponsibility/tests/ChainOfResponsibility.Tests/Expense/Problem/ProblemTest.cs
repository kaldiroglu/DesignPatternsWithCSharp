namespace dev.kaldiroglu.ChainOfResponsibility.Tests.Expense.Problem;

// These directives are inside the namespace on purpose. The test namespace
// Tests.Expense would otherwise hide the record type Expense.
using dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.ApproverChain;
using dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.Common;
using dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.LimitTable;
using dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.OneMethod;
using dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.SkippingTable;
using Xunit;
using static dev.kaldiroglu.ChainOfResponsibility.Tests.Printed;

/// <summary>
/// The three attempts of Part 1, on the six expenses the slides use. Elif leads the team
/// (1,000), Burak manages (10,000), Cem directs (50,000), Deniz is the CFO (200,000).
/// </summary>
public class ProblemTest
{
    private const string Source = "Expense/Problem/";

    /// <summary>The six expenses of the runnable classes, in their order.</summary>
    internal static readonly IReadOnlyList<Expense> Six =
    [
        new Expense("Emre", 800, "books"),
        new Expense("Emre", 5_000, "a laptop"),
        new Expense("Burak", 5_000, "a conference"),
        new Expense("Emre", 30_000, "a server"),
        new Expense("Cem", 30_000, "a training course"),
        new Expense("Emre", 500_000, "a new office")
    ];

    /// <summary>What the rule says for the six expenses: never your own, never above your limit.</summary>
    internal static readonly IReadOnlyList<string> TheRuleSays =
    [
        "approved by Elif",
        "approved by Burak",
        "approved by Cem",
        "approved by Cem",
        "approved by Deniz",
        "no one may approve it"
    ];

    private static readonly string[] Names = ["Elif", "Burak", "Cem", "Deniz"];

    private static LimitTable Table() =>
        new LimitTable().Add("Elif", 1_000).Add("Burak", 10_000).Add("Cem", 50_000).Add("Deniz", 200_000);

    /// <summary>Stage one keeps the rule for all six expenses.</summary>
    [Fact]
    public void StageOneIsCorrect()
    {
        ApprovalService service = new ApprovalService();
        Assert.Equal(TheRuleSays, Six.Select(service.Approve).ToList());
    }

    /// <summary>Stage one writes every approver's name in one method.</summary>
    [Fact]
    public void StageOneNamesEveryone()
    {
        string code = CodeOf(Source + "OneMethod/ApprovalService.cs");
        foreach (string name in Names)
        {
            // The name is in the condition and in the answer.
            Assert.Equal(2, CountOf(code, name));
        }
    }

    /// <summary>Stage one repeats the own-expense rule in every one of its four branches.</summary>
    [Fact]
    public void StageOneRepeatsTheRuleInEveryBranch()
    {
        string code = CodeOf(Source + "OneMethod/ApprovalService.cs");
        Assert.Equal(4, CountOf(code, "return \"approved by "));
        Assert.Equal(4, CountOf(code, "submitter != "));
    }

    /// <summary>Stage two keeps the rule for all six expenses.</summary>
    [Fact]
    public void StageTwoIsCorrect()
    {
        TeamLead lead = new TeamLead();
        Assert.Equal(TheRuleSays, Six.Select(lead.Approve).ToList());
    }

    /// <summary>Stage two copies the own-expense rule into each of its four classes.</summary>
    [Fact]
    public void StageTwoCopiesTheRuleIntoEveryClass()
    {
        foreach (string cls in new[] { "TeamLead", "Manager", "Director", "Cfo" })
        {
            Assert.Equal(1, CountOf(CodeOf(Source + "ApproverChain/" + cls + ".cs"), "expense.Submitter != "));
        }
    }

    /// <summary>In stage two each approver creates the next one by class, so the order is fixed in code.</summary>
    [Fact]
    public void StageTwoFixesTheOrder()
    {
        Assert.Equal(1, CountOf(CodeOf(Source + "ApproverChain/TeamLead.cs"), "new Manager()"));
        Assert.Equal(1, CountOf(CodeOf(Source + "ApproverChain/Manager.cs"), "new Director()"));
        Assert.Equal(1, CountOf(CodeOf(Source + "ApproverChain/Director.cs"), "new Cfo()"));
        Assert.Equal(0, CountOf(CodeOf(Source + "ApproverChain/Cfo.cs"), "new "));
    }

    /// <summary>Stage three has no names in its code: the names are rows added at startup.</summary>
    [Fact]
    public void StageThreeHasNoNames()
    {
        string code = CodeOf(Source + "LimitTable/LimitTable.cs");
        foreach (string name in Names)
        {
            Assert.Equal(0, CountOf(code, name));
        }
    }

    /// <summary>Stage three chooses by amount alone: Burak approves his own 5,000 and Cem his own 30,000.</summary>
    [Fact]
    public void StageThreeBreaksTheRule()
    {
        LimitTable table = Table();
        Assert.Equal(new[]
        {
            "approved by Elif",
            "approved by Burak",
            "approved by Burak",      // Burak's own conference
            "approved by Cem",
            "approved by Cem",        // Cem's own training course
            "no one may approve it"
        }, Six.Select(table.Approve).ToList());
    }

    /// <summary>5,000 is within the manager's limit of 10,000, and the manager is Burak.</summary>
    [Fact]
    public void BuraksConference()
    {
        Expense conference = new Expense("Burak", 5_000, "a conference");
        Assert.Equal("approved by Burak", Table().Approve(conference));
        Assert.Equal("approved by Cem", new ApprovalService().Approve(conference));
        Assert.Equal("approved by Cem", new TeamLead().Approve(conference));
    }

    /// <summary>Exactly two of the six expenses are approved by the person who spent the money in stage three.</summary>
    [Fact]
    public void TwoPeopleApprovedTheirOwn()
    {
        LimitTable table = Table();
        int own = Six.Count(e => table.Approve(e) == "approved by " + e.Submitter);
        Assert.Equal(2, own);
    }

    /// <summary>StageOneMain prints stage one's answer for each of the six expenses.</summary>
    [Fact]
    public void StageOneMainOutput()
    {
        Assert.Equal(new[]
        {
            "Emre, 800, books", "  stage one:   approved by Elif",
            "Emre, 5000, a laptop", "  stage one:   approved by Burak",
            "Burak, 5000, a conference", "  stage one:   approved by Cem",
            "Emre, 30000, a server", "  stage one:   approved by Cem",
            "Cem, 30000, a training course", "  stage one:   approved by Deniz",
            "Emre, 500000, a new office", "  stage one:   no one may approve it"
        }, By(global::dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.OneMethod.Main.Run));
    }

    /// <summary>StageTwoMain prints stage two's answer for each of the six expenses.</summary>
    [Fact]
    public void StageTwoMainOutput()
    {
        Assert.Equal(new[]
        {
            "Emre, 800, books", "  stage two:   approved by Elif",
            "Emre, 5000, a laptop", "  stage two:   approved by Burak",
            "Burak, 5000, a conference", "  stage two:   approved by Cem",
            "Emre, 30000, a server", "  stage two:   approved by Cem",
            "Cem, 30000, a training course", "  stage two:   approved by Deniz",
            "Emre, 500000, a new office", "  stage two:   no one may approve it"
        }, By(global::dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.ApproverChain.Main.Run));
    }

    /// <summary>In stage three the limits decide the order, not the order of the Add calls.</summary>
    [Fact]
    public void StageThreeOrderComesFromTheLimits()
    {
        LimitTable reversed = new LimitTable()
            .Add("Deniz", 200_000).Add("Cem", 50_000).Add("Burak", 10_000).Add("Elif", 1_000);
        LimitTable table = Table();
        Assert.Equal(Six.Select(table.Approve).ToList(), Six.Select(reversed.Approve).ToList());
    }

    /// <summary>StageThreeMain marks the two expenses approved by the person who spent them.</summary>
    [Fact]
    public void StageThreeMainOutput()
    {
        Assert.Equal(new[]
        {
            "Emre, 800, books", "  stage three: approved by Elif",
            "Emre, 5000, a laptop", "  stage three: approved by Burak",
            "Burak, 5000, a conference", "  stage three: approved by Burak  <- his own expense",
            "Emre, 30000, a server", "  stage three: approved by Cem",
            "Cem, 30000, a training course", "  stage three: approved by Cem  <- his own expense",
            "Emre, 500000, a new office", "  stage three: no one may approve it"
        }, By(global::dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.LimitTable.Main.Run));
    }

    private static SkippingLimitTable SkippingTable() =>
        new SkippingLimitTable().Add("Elif", 1_000).Add("Burak", 10_000).Add("Cem", 50_000).Add("Deniz", 200_000);

    /// <summary>The table that skips the submitter keeps the rule for all six expenses.</summary>
    [Fact]
    public void SkippingTableIsCorrect()
    {
        SkippingLimitTable table = SkippingTable();
        Assert.Equal(TheRuleSays, Six.Select(table.Approve).ToList());
    }

    /// <summary>Burak's 5,000 goes to Cem and Cem's 30,000 goes to Deniz in the skipping table.</summary>
    [Fact]
    public void SkippingTableMovesOn()
    {
        SkippingLimitTable table = SkippingTable();
        Assert.Equal("approved by Cem", table.Approve(new Expense("Burak", 5_000, "a conference")));
        Assert.Equal("approved by Deniz", table.Approve(new Expense("Cem", 30_000, "a training course")));
    }

    /// <summary>The skipping table applies the submitter rule itself, in a loop over the rows.</summary>
    [Fact]
    public void SkippingTableHoldsTheRuleInALoop()
    {
        string code = CodeOf(Source + "SkippingTable/SkippingLimitTable.cs");
        Assert.Equal(1, CountOf(code, "foreach ("));
        Assert.Equal(1, CountOf(code, "Submitter"));
        foreach (string name in Names)
        {
            Assert.Equal(0, CountOf(code, name));
        }
    }

    /// <summary>SkippingTableMain prints the rule's answer for each of the six expenses.</summary>
    [Fact]
    public void SkippingTableMainOutput()
    {
        Assert.Equal(new[]
        {
            "Emre, 800, books", "  skipping table: approved by Elif",
            "Emre, 5000, a laptop", "  skipping table: approved by Burak",
            "Burak, 5000, a conference", "  skipping table: approved by Cem",
            "Emre, 30000, a server", "  skipping table: approved by Cem",
            "Cem, 30000, a training course", "  skipping table: approved by Deniz",
            "Emre, 500000, a new office", "  skipping table: no one may approve it"
        }, By(global::dev.kaldiroglu.ChainOfResponsibility.Expense.Problem.SkippingTable.Main.Run));
    }
}
