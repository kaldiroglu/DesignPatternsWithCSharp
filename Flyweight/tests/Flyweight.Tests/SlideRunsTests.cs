using System.Reflection;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace dev.kaldiroglu.Flyweight.Tests;

/// <summary>
/// Every runner entry named by a slide of this pattern: it must return normally and print
/// the lines the slide quotes. A slide that shows code and no figure gets the line that shows
/// the slide's claim. Timestamps are left out.
/// </summary>
public class SlideRunsTests
{
    [Theory]
    [InlineData("gof-font-ranges", "flyweight is a nice solution", "'n' @ (27,0) : Times", "'l' @ (0,1) : Courier")]
    [InlineData("forest-problem", "Distinct kinds       : 2", "Textures loaded      : 10000", "Texture bytes held   : 40,960,000")]
    [InlineData("forest", "Textures loaded      : 2", "Texture bytes held   : 8,192")]
    [InlineData("book-wrong", "this book")]
    [InlineData("book-correct", "Character occurrences in the book : 236", "Distinct flyweights allocated     : 29", "Occurrences that cost no object   : 207")]
    [InlineData("quote-problem", "Instruments in the universe         : 4", "Distinct symbol objects retained    : 100,000")]
    public void PrintsWhatTheSlideQuotes(string entry, params string[] lines)
    {
        var printed = Printed.By("Flyweight", entry);

        foreach (var line in lines)
        {
            Assert.Contains(line, printed);
        }
    }
}

/// <summary>Runs a demo program in this process and returns what it printed.</summary>
internal static class Printed
{
    public static string By(string assembly, params string[] args)
    {
        var original = Console.Out;
        var buffer = new StringWriter();
        Console.SetOut(buffer);
        try
        {
            Assembly.Load(assembly).EntryPoint!.Invoke(null, [args]);
        }
        finally
        {
            Console.SetOut(original);
        }

        return buffer.ToString().Replace("\r\n", "\n");
    }
}
