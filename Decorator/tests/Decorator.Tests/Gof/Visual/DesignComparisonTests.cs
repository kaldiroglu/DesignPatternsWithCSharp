using dev.kaldiroglu.Decorator.Gof.Visual;
using dev.kaldiroglu.Decorator.Gof.Visual.Problem;
using dev.kaldiroglu.Decorator.Gof.Visual.Solution;
using Xunit;
using ProblemTextView = dev.kaldiroglu.Decorator.Gof.Visual.Problem.TextView;
using SolutionTextView = dev.kaldiroglu.Decorator.Gof.Visual.Solution.TextView;

namespace dev.kaldiroglu.Decorator.Tests.Gof.Visual;

/// <summary>
/// The two designs are worth comparing only if they do the same thing. These tests prove
/// they produce identical output, so every remaining difference is a difference of design.
/// </summary>
public class DesignComparisonTests
{
    private const string Text = "hello there";

    [Fact(DisplayName = "subclassing and decorating draw the same picture — scrollbar inside")]
    public void SameOutputScrollbarInside()
    {
        var bySubclassing = ProblemTextView.Render(new BorderedScrolledTextView(5, 2, Text));
        var byDecorating = IVisualComponent.Render(
            new BorderDecorator(new ScrollDecorator(new SolutionTextView(5, 2, Text))));

        Assert.Equal(bySubclassing, byDecorating);
    }

    [Fact(DisplayName = "subclassing and decorating draw the same picture — scrollbar outside")]
    public void SameOutputScrollbarOutside()
    {
        var bySubclassing = ProblemTextView.Render(new ScrolledBorderedTextView(5, 2, Text));
        var byDecorating = IVisualComponent.Render(
            new ScrollDecorator(new BorderDecorator(new SolutionTextView(5, 2, Text))));

        Assert.Equal(bySubclassing, byDecorating);
    }

    [Fact(DisplayName = "the pictures are exactly these strings, character for character")]
    public void ThePicturesThemselves()
    {
        // The exact strings the deck shows.
        // Border(Scroll(text)) — the scrollbar is inside the border, so the border grows
        // around it. This is the left-hand picture on the deck's "what it actually draws".
        Assert.Equal(
            "+------+\n|hello^|\n|therev|\n+------+",
            IVisualComponent.Render(
                new BorderDecorator(new ScrollDecorator(new SolutionTextView(5, 2, Text)))));

        Assert.Equal(
            "+-----+^\n|hello|#\n|there|#\n+-----+v",
            IVisualComponent.Render(
                new ScrollDecorator(new BorderDecorator(new SolutionTextView(5, 2, Text)))));
    }

    [Fact(DisplayName = "GoF consequence 1 (more flexibility than static inheritance): a responsibility can be added twice")]
    public void ABorderTwiceOver()
    {
        var twice = IVisualComponent.Render(
            new BorderDecorator(new BorderDecorator(new SolutionTextView(5, 2, Text))));

        Assert.Equal("+-------+\n|+-----+|\n||hello||\n||there||\n|+-----+|\n+-------+", twice);
    }

    [Fact(DisplayName = "the difference is in what a third embellishment would cost")]
    public void CostOfTheNextEmbellishment()
    {
        // Problem: the plain view and one subclass for each embellishment in each order.
        // Solution: the plain view, the abstract Decorator and one decorator for each
        // embellishment, whatever the order.
        var problemClasses = Census.In(ProblemNamespace).Count(t => t.IsClass);
        var solutionClasses = Census.In(SolutionNamespace).Count(t => t.IsClass);
        var decorators = Census.In(SolutionNamespace)
            .Count(t => t.BaseType == typeof(global::dev.kaldiroglu.Decorator.Gof.Visual.Solution.Decorator));

        Assert.Equal(5, problemClasses);
        Assert.Equal(4, solutionClasses);
        Assert.Equal(2, decorators);
        Assert.Equal(11, ClassesFor(3) - problemClasses);
        Assert.Equal(2 + decorators, solutionClasses);
    }

    [Fact(DisplayName = "gof-visual-problem: the counts it prints are counted from the namespace")]
    public void ProblemRunCountsWhatItPrints()
    {
        var subclasses = Census.In(ProblemNamespace)
            .Where(t => t != typeof(ProblemTextView) && typeof(ProblemTextView).IsAssignableFrom(t))
            .ToList();
        var embellishments = subclasses.Count(t => t.BaseType == typeof(ProblemTextView));
        var withScrollbar = Census.In(ProblemNamespace)
            .Count(t => t.GetMethod("DrawScrollbar",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static
                | System.Reflection.BindingFlags.DeclaredOnly) is not null);
        var more = ClassesFor(embellishments + 1) - ClassesFor(embellishments);

        Assert.Equal(1 + subclasses.Count, ClassesFor(embellishments));
        Assert.Equal(3, withScrollbar);

        var printed = Printed.By("Decorator.Demo", "gof-visual-problem");
        Assert.Contains($"{Census.Capitalized(subclasses.Count)} subclasses for {Census.Word(embellishments)} "
                        + "embellishments", printed);
        Assert.Contains($"the scrollbar is written out\n{Census.Word(withScrollbar)} times.", printed);
        Assert.Contains($"A third embellishment would need {Census.Word(more)} more classes.", printed);
    }

    private const string ProblemNamespace = "dev.kaldiroglu.Decorator.Gof.Visual.Problem";
    private const string SolutionNamespace = "dev.kaldiroglu.Decorator.Gof.Visual.Solution";

    /// <summary>The plain view plus one class for every non-empty selection of n, in every order.</summary>
    private static int ClassesFor(int n)
    {
        var total = 1;
        for (var k = 1; k <= n; k++)
        {
            var arrangements = 1;
            for (var i = 0; i < k; i++)
            {
                arrangements *= n - i;
            }

            total += arrangements;
        }

        return total;
    }
}
