using System.Reflection;
using Xunit;
using P = global::dev.kaldiroglu.Visitor.Gof.Problem;
using S = global::dev.kaldiroglu.Visitor.Gof.Solution;

namespace dev.kaldiroglu.Visitor.Tests.Gof;

/// <summary>
/// GoF's compiler (Design Patterns, pp. 331-344), before and after the pattern, on the
/// program y = 2, x = y + 1, z = w + x.
/// </summary>
public class CompilerTests
{
    private static readonly string[] Code =
        ["PUSH 2", "STORE y", "LOAD y", "PUSH 1", "ADD", "STORE x", "LOAD w", "LOAD x", "ADD", "STORE z"];

    private static List<S.INode> Program() =>
    [
        new S.AssignmentNode("y", new S.ConstantNode(2)),
        new S.AssignmentNode("x", new S.AddNode(new S.VariableRefNode("y"), new S.ConstantNode(1))),
        new S.AssignmentNode("z", new S.AddNode(new S.VariableRefNode("w"), new S.VariableRefNode("x")))
    ];

    private static List<P.INode> ProgramBefore() =>
    [
        new P.AssignmentNode("y", new P.ConstantNode(2)),
        new P.AssignmentNode("x", new P.AddNode(new P.VariableRefNode("y"), new P.ConstantNode(1))),
        new P.AssignmentNode("z", new P.AddNode(new P.VariableRefNode("w"), new P.VariableRefNode("x")))
    ];

    /// <summary>Methods written in the type itself, without property accessors.</summary>
    private static IEnumerable<string> DeclaredMethodNames(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                        BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .Select(m => m.Name);

    [Fact]
    public void TypeChecking()
    {
        var checker = new S.TypeCheckingVisitor();
        Program().ForEach(statement => statement.Accept(checker));

        Assert.Equal(["w is used before it is assigned"], checker.Errors);
    }

    [Fact]
    public void CodeGeneration()
    {
        var generator = new S.CodeGeneratingVisitor();
        Program().ForEach(statement => statement.Accept(generator));

        Assert.Equal(Code, generator.Code);
        Assert.Equal(["LOAD w", "LOAD x", "ADD", "STORE z"], Code[6..10]);
    }

    [Fact]
    public void PrettyPrinting()
    {
        var lines = new List<string>();
        foreach (var statement in Program())
        {
            var printer = new S.PrettyPrintingVisitor();
            statement.Accept(printer);
            lines.Add(printer.Text);
        }

        Assert.Equal(["y = 2", "x = y + 1", "z = w + x"], lines);
    }

    [Fact]
    public void BeforeThePatternTheSameResults()
    {
        var assigned = new HashSet<string>();
        var errors = new List<string>();
        var code = new List<string>();
        var lines = new List<string>();
        foreach (var statement in ProgramBefore())
        {
            lines.Add(statement.PrettyPrint());
            statement.TypeCheck(assigned, errors);
            statement.GenerateCode(code);
        }

        Assert.Equal(["y = 2", "x = y + 1", "z = w + x"], lines);
        Assert.Equal(["w is used before it is assigned"], errors);
        Assert.Equal(Code, code);
    }

    [Fact]
    public void FourNodesThreeJobs()
    {
        Type[] nodes = [typeof(P.AssignmentNode), typeof(P.VariableRefNode), typeof(P.ConstantNode), typeof(P.AddNode)];
        string[] jobNames = ["TypeCheck", "GenerateCode", "PrettyPrint"];

        Assert.Equal(3, typeof(P.INode).GetMethods().Length);
        foreach (var node in nodes)
        {
            var jobs = DeclaredMethodNames(node).Where(jobNames.Contains).ToList();
            Assert.True(jobs.Count == 3, node.Name);
        }
    }

    [Fact(DisplayName = "Before the pattern, a new job changes the INode interface and all four node classes")]
    public void ANewJobChangesFiveFiles()
    {
        Type[] nodes = [typeof(P.AssignmentNode), typeof(P.VariableRefNode), typeof(P.ConstantNode), typeof(P.AddNode)];

        // Each job is an abstract member of the interface, with no default body ...
        Assert.True(typeof(P.INode).IsInterface);
        foreach (var job in typeof(P.INode).GetMethods())
        {
            Assert.True(job.IsAbstract, job.Name);
        }

        // ... and every node class implements the interface itself, so a new job is a new
        // method in the interface and in each of the four classes: five files.
        foreach (var node in nodes)
        {
            Assert.True(node.GetInterfaces().Contains(typeof(P.INode)), node.Name);
        }

        Assert.Equal(5, 1 + nodes.Length);
    }

    [Fact]
    public void NodesOnlyAccept()
    {
        Assert.Equal(["Accept"], typeof(S.INode).GetMethods().Select(m => m.Name));
        Assert.Equal(["VisitAdd", "VisitAssignment", "VisitConstant", "VisitVariableRef"],
            typeof(S.INodeVisitor).GetMethods().Select(m => m.Name).Order(StringComparer.Ordinal));
    }

    /// <summary>One node held as an INode: Accept calls VisitConstant, and each visitor does its own job.</summary>
    [Fact]
    public void OneAcceptTwoJobs()
    {
        S.INode node = new S.ConstantNode(2);
        var generator = new S.CodeGeneratingVisitor();
        var printer = new S.PrettyPrintingVisitor();
        node.Accept(generator);
        node.Accept(printer);
        Assert.Equal(["PUSH 2"], generator.Code);
        Assert.Equal("2", printer.Text);
    }

    /// <summary>What both designs print for y = 2, x = y + 1, z = w + x.</summary>
    private static readonly string[] Body =
    [
        "y = 2", "x = y + 1", "z = w + x",
        "Errors: [w is used before it is assigned]",
        "Code:   [PUSH 2, STORE y, LOAD y, PUSH 1, ADD, STORE x, LOAD w, LOAD x, ADD, STORE z]"
    ];

    [Fact]
    public void ProblemMainOutput()
    {
        Assert.Equal([.. Body, "Each of the three jobs is written in all four node classes."],
            Printed.By(P.Main.Run));
    }

    [Fact]
    public void SolutionMainOutput()
    {
        Assert.Equal(Body, Printed.By(S.Main.Run));
    }
}
