using dev.kaldiroglu.Facade.Gof;

using Xunit;

namespace dev.kaldiroglu.Facade.Gof.Tests;

/// <summary>Verifies the Compiler facade over the compiler subsystem (GoF p. 185).</summary>
public class CompilerTests
{
    private readonly Compiler _compiler = new();

    [Fact]
    public void CompilesAssignment()
    {
        BytecodeStream output = _compiler.Compile("x = 3\n");
        Assert.Equal(new[] { "PUSH 3", "STORE x" }, output.Instructions);
    }

    [Fact]
    public void CompilesBinaryExpression()
    {
        BytecodeStream output = _compiler.Compile("z = x + y\n");
        Assert.Equal(new[] { "LOAD x", "LOAD y", "ADD", "STORE z" }, output.Instructions);
    }

    [Fact]
    public void CompilesWholeProgram()
    {
        const string source =
            """
            x = 3
            y = 4
            z = x + y - 1
            return z
            """;

        BytecodeStream output = _compiler.Compile(source);

        Assert.Equal(new[]
        {
            "PUSH 3", "STORE x",
            "PUSH 4", "STORE y",
            "LOAD x", "LOAD y", "ADD", "PUSH 1", "SUB", "STORE z",
            "LOAD z", "RETURN"
        }, output.Instructions);
    }

    private const string Program =
        """
        x = 3
        y = 4
        z = x + y - 1
        return z
        """;

    private static readonly string[] StackCode =
    [
        "PUSH 3", "STORE x", "PUSH 4", "STORE y",
        "LOAD x", "LOAD y", "ADD", "PUSH 1", "SUB", "STORE z",
        "LOAD z", "RETURN",
    ];

    private static readonly string[] RiscCode =
    [
        "LOADI R0, 3", "STORE x, R0", "LOADI R1, 4", "STORE y, R1",
        "LOAD R2, x", "LOAD R3, y", "ADD R4, R2, R3", "LOADI R5, 1", "SUB R6, R4, R5",
        "STORE z, R6", "LOAD R7, z", "RET R7",
    ];

    [Fact(DisplayName = "A client that needs more can still reach the subsystem directly")]
    public void TheSubsystemStaysReachable()
    {
        // GoF consequence 3, p. 188: "It doesn't prevent applications from using subsystem
        // classes if they need to."
        var output = new BytecodeStream();
        var scanner = new Scanner(Program);
        var builder = new ProgramNodeBuilder();
        new Parser().Parse(scanner, builder);
        builder.GetRootNode().Traverse(new RiscCodeGenerator(output));

        Assert.Equal(RiscCode, output.Instructions);
    }

    [Fact(DisplayName = "And the facade itself offers the same choice, one level up")]
    public void TheFacadeExposesTheChoiceItself()
    {
        var stack = new BytecodeStream();
        var risc = new BytecodeStream();

        _compiler.Compile(Program, new StackMachineCodeGenerator(stack));
        _compiler.Compile(Program, new RiscCodeGenerator(risc));

        Assert.Equal(StackCode, stack.Instructions);
        Assert.Equal(RiscCode, risc.Instructions);
    }

    [Fact]
    public void CompilesToRiscTarget()
    {
        var output = new BytecodeStream();
        _compiler.Compile("z = x + y\n", new RiscCodeGenerator(output));
        Assert.Equal(new[]
        {
            "LOAD R0, x",
            "LOAD R1, y",
            "ADD R2, R0, R1",
            "STORE z, R2"
        }, output.Instructions);
    }
}
