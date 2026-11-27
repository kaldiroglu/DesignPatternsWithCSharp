using System.Reflection;
using Xunit;
using F = global::dev.kaldiroglu.Visitor.File.Pattern1;

namespace dev.kaldiroglu.Visitor.Tests.File;

/// <summary>
/// Text files and XML files: type tests in FileOperator, then a visitor. The checks are
/// random, so these tests use a visitor that always answers the same way.
/// </summary>
public class FileTests
{
    private const string Source = "File/";

    /// <summary>A visitor with a fixed answer for each kind of file.</summary>
    private sealed record Fixed(bool Text, bool Xml) : F.IVisitor
    {
        public bool Visit(F.TextFile file) => Text;

        public bool Visit(F.XMLFile file) => Xml;
    }

    private static IEnumerable<string> DeclaredMethodNames(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                        BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name);

    [Fact]
    public void ASecondVisitor()
    {
        Assert.Equal(new[]
        {
            "", "Opening the file: Notes.txt", "Anyone may read the file: Notes.txt",
            "Reading the file: Notes.txt", "Closing the file: Notes.txt",
            "", "Pay.xml is opened.", "Only an admin may read the file: Pay.xml", "Pay.xml is closed."
        }, Printed.By(F.AccessMain.Run));
        Assert.True(new F.XMLFile("Pay.xml").Accept(new F.AccessVisitor(true)));
    }

    [Fact]
    public void AcceptReturnsTheVisitorsAnswer()
    {
        F.File text = new F.TextFile("a.txt");
        F.File xml = new F.XMLFile("b.xml");

        Assert.True(text.Accept(new Fixed(true, false)));
        Assert.False(xml.Accept(new Fixed(true, false)));
        Assert.False(text.Accept(new Fixed(false, true)));
        Assert.True(xml.Accept(new Fixed(false, true)));
    }

    [Fact]
    public void ReadOnlyWhenAllowed()
    {
        F.File text = new F.TextFile("a.txt");
        F.IVisitor refuses = new Fixed(false, false);

        var lines = Printed.By(() =>
        {
            text.Open();
            if (text.Accept(refuses))
            {
                text.Read();
            }

            text.Close();
        });

        Assert.Equal(["", "Opening the file: a.txt", "Closing the file: a.txt"], lines);
    }

    [Fact]
    public void TheChecksMovedToTheVisitor()
    {
        foreach (var file in new[] { typeof(F.TextFile), typeof(F.XMLFile) })
        {
            var names = DeclaredMethodNames(file).ToList();
            Assert.False(names.Contains("CheckFormat"), file.Name);
            Assert.False(names.Contains("Validate"), file.Name);
        }

        Assert.Equal(2, typeof(F.IVisitor).GetMethods().Length);
        Assert.Equal(2, DeclaredMethodNames(typeof(F.FileVisitor)).Count());
    }

    [Fact]
    public void TypeTestsAndCasts()
    {
        // A type test, "is XMLFile", and a cast, "(TextFile)aFile".
        var operatorCode = Printed.CodeOf(Source + "Problem2/FileOperator.cs");
        Assert.Contains("aFile is XMLFile", operatorCode);
        Assert.Contains("(TextFile)aFile", operatorCode);

        // The visitor prints sentences such as "It is a valid XML file", so strings are removed first.
        var visitor = Printed.WithoutStrings(Printed.CodeOf(Source + "Pattern1/FileVisitor.cs"));
        Assert.Equal(0, Printed.CountOf(visitor, @"\bis\b"));
    }

    /// <summary>A third kind of file, which FileOperator has no branch for.</summary>
    private sealed class PdfFile(string name) : global::dev.kaldiroglu.Visitor.File.Problem2.File(name)
    {
        public override void Open() { }

        public override void Read() { }

        public override void Close() { }
    }

    [Fact(DisplayName = "FileOperator casts every file that is not XML to TextFile, so a third kind of file fails")]
    public void AThirdKindOfFileFails()
    {
        var fileOperator = new global::dev.kaldiroglu.Visitor.File.Problem2.FileOperator();

        // The else branch has no type test: it casts whatever is left to TextFile.
        Assert.Throws<InvalidCastException>(() => fileOperator.Operate([new PdfFile("Report.pdf")]));
    }

    [Fact(DisplayName = "The visitor works from outside, so the file class gained a public Name")]
    public void TheVisitorNeedsAGetter()
    {
        Assert.NotNull(typeof(F.File).GetProperty("Name", BindingFlags.Public | BindingFlags.Instance));
        Assert.Null(typeof(global::dev.kaldiroglu.Visitor.File.Problem2.File)
            .GetProperty("Name", BindingFlags.Public | BindingFlags.Instance));
        Assert.Contains("file.Name", Printed.CodeOf(Source + "Pattern1/FileVisitor.cs"));
    }

    [Fact]
    public void FourTimesInFive()
    {
        var visitor = Printed.CodeOf(Source + "Pattern1/FileVisitor.cs");
        Assert.Equal(2, Printed.CountOf(visitor, @"random < 0\.80"));
    }
}
