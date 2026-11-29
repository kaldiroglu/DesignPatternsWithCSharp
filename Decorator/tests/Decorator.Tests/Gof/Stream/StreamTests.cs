using dev.kaldiroglu.Decorator.Gof.Stream;
using dev.kaldiroglu.Decorator.Gof.Stream.Problem;
using Xunit;
using SolutionAscii = dev.kaldiroglu.Decorator.Gof.Stream.Solution.ASCII7Stream;
using SolutionCompressing = dev.kaldiroglu.Decorator.Gof.Stream.Solution.CompressingStream;
using SolutionFile = dev.kaldiroglu.Decorator.Gof.Stream.Solution.FileStream;
using SolutionSocket = dev.kaldiroglu.Decorator.Gof.Stream.Solution.SocketStream;

namespace dev.kaldiroglu.Decorator.Tests.Gof.Stream;

/// <summary>
/// GoF's stream example, from Known Uses (pp. 183–184). The same pattern with no graphics in
/// it at all.
/// </summary>
public class StreamTests
{
    [Fact(DisplayName = "the codecs do what the streams claim")]
    public void Codecs()
    {
        Assert.Equal("3a", global::dev.kaldiroglu.Decorator.Gof.Stream.Codecs.Compress("aaa"));
        Assert.Equal("cafe", global::dev.kaldiroglu.Decorator.Gof.Stream.Codecs.ToAscii7("café"));
    }

    [Fact(DisplayName = "subclassing and decorating write the same bytes")]
    public void SameOutput()
    {
        var bySubclassing = new CompressingASCII7FileStream(8);
        bySubclassing.PutInt(12);
        bySubclassing.PutString(" aaa café");
        bySubclassing.Close();

        var file = new SolutionFile(8);
        var byDecorating = new SolutionAscii(new SolutionCompressing(file, 8), 8);
        byDecorating.PutInt(12);
        byDecorating.PutString(" aaa café");
        byDecorating.Close();

        Assert.Equal(bySubclassing.Contents(), file.Contents());
    }

    [Fact(DisplayName = "the same decorator over a different destination, and no new class")]
    public void TheSameDecoratorElsewhere()
    {
        var socket = new SolutionSocket(8);
        var toSocket = new SolutionCompressing(socket, 8);
        toSocket.PutString("aaabbb");
        toSocket.Close();

        var file = new SolutionFile(8);
        var toFile = new SolutionCompressing(file, 8);
        toFile.PutString("aaabbb");
        toFile.Close();

        Assert.Equal("3a3b", socket.Contents());
        Assert.Equal(socket.Contents(), file.Contents());
    }

    [Fact(DisplayName = "closing the outermost stream closes every stream beneath it")]
    public void CloseIsForwarded()
    {
        var file = new SolutionFile(1024);
        var chain = new SolutionAscii(new SolutionCompressing(file, 1024), 1024);
        chain.PutString("café");
        chain.Close(); // nobody holds a reference to `file` except the chain

        Assert.Equal("cafe", file.Contents());
    }

    private const string ProblemNamespace = "dev.kaldiroglu.Decorator.Gof.Stream.Problem";
    private const string SolutionNamespace = "dev.kaldiroglu.Decorator.Gof.Stream.Solution";

    [Fact(DisplayName = "two axes: transformations x destinations, added instead of multiplied")]
    public void TheArithmetic()
    {
        var streamType = typeof(global::dev.kaldiroglu.Decorator.Gof.Stream.Stream);

        // Problem: every combination is a concrete subclass of a destination.
        // Solution: the destinations and one decorator per transformation, plus the abstract
        // StreamDecorator, which is not counted because it is not concrete.
        Assert.Equal(6, Census.ConcreteSubtypes(ProblemNamespace, streamType).Count);
        Assert.Equal(4, Census.ConcreteSubtypes(SolutionNamespace, streamType).Count);
    }

    [Fact(DisplayName = "gof-stream-problem: the counts it prints are counted from the namespace")]
    public void ProblemRunCountsWhatItPrints()
    {
        var streamType = typeof(global::dev.kaldiroglu.Decorator.Gof.Stream.Stream);
        var classes = Census.ConcreteSubtypes(ProblemNamespace, streamType).Count;
        var destinations = Census.In(ProblemNamespace).Count(t => t.BaseType == streamType);
        var transformations = typeof(global::dev.kaldiroglu.Decorator.Gof.Stream.Codecs)
            .GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Count(m => m.ReturnType == typeof(string));

        Assert.Equal(2, destinations);
        Assert.Equal(2, transformations);

        var printed = Printed.By("Decorator.Demo", "gof-stream-problem");
        Assert.Contains($"{Census.Capitalized(classes)} classes exist to cover {Census.Word(destinations)} "
                        + $"destinations and {Census.Word(transformations)} transformations.", printed);
        Assert.Contains($"would be {Census.Word(destinations)} classes more, one for each destination.", printed);
    }

    [Fact(DisplayName = "gof-stream-problem: the socket stream repeats the file stream's body, and the printed pair differs")]
    public void TheRepeatedBodyIsTheOneNamed()
    {
        var file = Census.MemberText("Gof/Stream/Problem/CompressingFileStream.cs", "HandleBufferFull");
        var socket = Census.MemberText("Gof/Stream/Problem/CompressingSocketStream.cs", "HandleBufferFull");
        var both = Census.MemberText("Gof/Stream/Problem/CompressingASCII7FileStream.cs", "HandleBufferFull");

        Assert.Equal(file, socket);
        Assert.NotEqual(both, socket);
        Assert.NotEqual(typeof(CompressingFileStream).BaseType, typeof(CompressingSocketStream).BaseType);

        var printed = Printed.By("Decorator.Demo", "gof-stream-problem");
        Assert.Contains("CompressingSocketStream repeats the body of CompressingFileStream; only\n"
                        + "the base class differs.", printed);
    }

    [Fact(DisplayName = "gof-stream: the four classes it prints are the concrete streams of the namespace")]
    public void SolutionRunCountsWhatItPrints()
    {
        var classes = Census.ConcreteSubtypes(SolutionNamespace,
            typeof(global::dev.kaldiroglu.Decorator.Gof.Stream.Stream)).Count;

        Assert.Contains($"{Census.Capitalized(classes)} classes cover every destination",
            Printed.By("Decorator.Demo", "gof-stream"));
    }
}
