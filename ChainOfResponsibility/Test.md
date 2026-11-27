# Tests — Chain of Responsibility

*Claude Opus 5.5 (claude-opus-5-5) — Created on 2026-10-09*

For further enquiry please contact Akin Kaldiroglu at akin@kaldiroglu.dev

62 xUnit tests in one project, `tests/ChainOfResponsibility.Tests`. All of them are **unit
tests**: no process boundary, no network. Five tests read source files of the library, and
ten tests capture `Console.Out`.

The tests are ported from the JUnit tests of the Java repository
(`src/test/java/dev/kaldiroglu/dp/behavioral/chainOfResponsibility`). Each Java test class
has one C# test class with the same name, each Java test method has one `[Fact]` with the
same name in PascalCase, and the expected values are the same. The Java `@DisplayName` text
is the `<summary>` of each test.

## Helpers

`Printed.cs` is the port of the Java `Printed` class:

- `By(action)` runs the action with `Console.Out` sent to a `StringWriter`, puts the old
  writer back in `finally`, and returns the printed lines as Java's `String.lines()` does.
- `CodeOf(path)` reads a source file under `src/ChainOfResponsibility` and removes every
  comment. It finds the folder from `CallerFilePath`, as `Bridge.Tests` does, so the tests do
  not depend on the working directory.
- `CountOf(text, needle)` counts how many times the needle occurs.

`AssemblyInfo.cs` turns off parallel test runs, because tests that capture `Console.Out`
would otherwise take the output of other test classes.

## Layout

| File | Tests | What it tests |
|---|---|---|
| `Expense/Problem/ProblemTest.cs` | 18 | The three Part 1 designs on six expenses. Stage one repeats the own-expense rule in all four branches, and stage two copies it into all four classes. In stage three the limits decide the order, not the order of the `Add` calls. Stage three lets Burak and Cem approve their own; the skipping table gives the rule's answers with the submitter check and a loop in the table; source checks count the names and the `new` calls; the output of `OneMethod.Main`, `ApproverChain.Main`, `LimitTable.Main` and `SkippingTable.Main`. |
| `Expense/Solution/SolutionTest.cs` | 9 | The chain gives the six answers the rule asks for, the audit log sees 6, a finance check is one more link, no link names another, and the output of `SixExpensesMain` and `AuditLogMain`. |
| `Expense/ListChain/ListChainTest.cs` | 6 | The chain kept as a list gives the same six answers as the chain with a next field; no handler has a field for another; one loop does the passing; the list order is the chain order; the audit log sees all six; the output of `ListChainMain`. |
| `Gof/HelpTest.cs` | 8 | GoF's context-sensitive help: a button, its dialog and the application answer in turn; the application is not a widget, so `HelpHandler` keeps a successor field; the help desk before the pattern; the output of the problem's and the solution's `Main`, and the same help for the first three controls in both. |
| `Gof/Parent/ParentLinkTest.cs` | 4 | The help chain made from the parent field: the same help as with a successor field; `parent` is the only field that holds a widget; `Path` and `HandleHelp` both follow it; the output of `Gof.Parent.Main`. |
| `CallCenter/CallCenterTest.cs` | 9 | Standard, gold and VIP customers reach the first desk that serves them; a higher desk serves lower customers; with the VIP desk first it answers all three, so the order matters; a customer no desk serves is told so; the VIP desk has no next desk; the exact output of `Main` and `VipFirstMain`. |
| `Hw/Middleware/MiddlewareTest.cs` | 3 | Homework 2: every link runs, the admin check stops a request, the list decides the order. |
| `Hw/CashDispenser/NoteSlotTest.cs` | 3 | Homework 3: each slot pays its part; 380 and 260 leave 10 that cannot be paid. |
| `Hw/Maintenance/MaintenanceTest.cs` | 2 | Homework 1: each request finds its developer; a request nobody takes goes back to the team lead. |

Java has the same 9 test classes and 62 test methods. Every one is ported.

## Changes from the Java tests

- **`HelpTest.TheHelpDeskKnowsEveryControl` counts different text for the same four names.**
  The Java `HelpDesk` is a `switch` statement, and the test counts `case "` and `, "`. The C#
  `HelpDesk` is a switch expression, so the test counts `" =>` (each name before an arrow)
  and `" or "` (two names on one arm). The expected value is still 4: print button, ok
  button, printer list and print dialog.
- **`HelpTest.NobodyHasHelp` passes `null!` to `Application`.** The C# constructor takes a
  non-nullable `string`; the `!` only tells the compiler that the null is on purpose.
- **`SolutionTest.AFinanceCheckIsOneMoreLink` uses a small private class** where the Java
  uses an anonymous subclass of `ExpenseHandler`. C# has no anonymous subclasses.

No test failed, and no behavior difference between the C# and the Java was found.

## Run it with

```bash
cd ~/"Development/NET/Design Patterns/Design Patterns with CSharp/ChainOfResponsibility"

# all 62
~/.dotnet/dotnet test ChainOfResponsibility.sln

# one class
~/.dotnet/dotnet test ChainOfResponsibility.sln --filter "FullyQualifiedName~ProblemTest"
```

`dotnet` on `PATH` cannot build `net10.0`; use `~/.dotnet/dotnet`.
