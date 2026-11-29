using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace dev.kaldiroglu.Decorator.Tests;

/// <summary>
/// Counts the types in a namespace and reads source text, so a figure that a run prints is
/// checked against the code rather than restated.
/// </summary>
public static class Census
{
    private static readonly string[] Words =
    [
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
        "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen"
    ];

    /// <summary>Every top-level type declared directly in this namespace, ignoring the compiler's own.</summary>
    public static IReadOnlyList<Type> In(string @namespace) =>
        typeof(global::dev.kaldiroglu.Decorator.Gof.Stream.Stream).Assembly.GetTypes()
            .Where(t => t.Namespace == @namespace)
            .Where(t => !t.IsNested)
            .Where(t => !t.IsDefined(typeof(CompilerGeneratedAttribute), false))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();

    /// <summary>Concrete classes in this namespace assignable to <paramref name="root"/>, the root excluded.</summary>
    public static IReadOnlyList<Type> ConcreteSubtypes(string @namespace, Type root) =>
        In(@namespace).Where(t => root.IsAssignableFrom(t) && t != root && t.IsClass && !t.IsAbstract).ToList();

    /// <summary>A count as a lower-case English word, as the printed text writes it.</summary>
    public static string Word(int count) => Words[count];

    /// <summary>The same word with a capital first letter, for the start of a sentence.</summary>
    public static string Capitalized(int count) => char.ToUpperInvariant(Word(count)[0]) + Word(count)[1..];

    /// <summary>
    /// The text of one member, from its name to the end of its first statement, comments
    /// removed and whitespace collapsed. Enough for the expression-bodied members compared here.
    /// </summary>
    public static string MemberText(string relativePath, string memberName)
    {
        var code = File.ReadAllText(Path.Combine(SourceRoot, relativePath));
        code = Regex.Replace(code, @"/\*.*?\*/", "", RegexOptions.Singleline);
        code = Regex.Replace(code, @"//[^\n]*", "");
        var start = code.IndexOf(memberName + "(", StringComparison.Ordinal);
        if (start < 0)
        {
            throw new InvalidOperationException($"{memberName} not found in {relativePath}");
        }

        var end = code.IndexOf(';', start);
        return Regex.Replace(code[start..(end + 1)], @"\s+", " ");
    }

    /// <summary>
    /// Where the library's sources live, anchored at compile time. <c>CallerFilePath</c> is
    /// filled in at the call site, so it is captured here, in this file.
    /// </summary>
    private static string SourceRoot =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", "src", "Decorator"));

    private static string ThisFile([CallerFilePath] string path = "") => path;
}
