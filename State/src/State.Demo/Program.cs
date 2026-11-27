// Several examples have a class called Main or Test, the order's
// problem and solution both have a SecondShipmentMain, and several
// namespaces share a name with their main class (Order, Door, Person).
// Aliases name them apart.
using OrderProblemStageOneMain = dev.kaldiroglu.State.Order.Problem.Flags.Main;
using OrderProblemStageTwoMain = dev.kaldiroglu.State.Order.Problem.Switching.Main;
using OrderProblemStageThreeMain = dev.kaldiroglu.State.Order.Problem.EnumStates.Main;
using OrderProblemSecondShipmentMain = dev.kaldiroglu.State.Order.Problem.EnumStates.SecondShipmentMain;
using OrderRefusedRequestMain = dev.kaldiroglu.State.Order.Solution.RefusedRequestMain;
using OrderSecondShipmentMain = dev.kaldiroglu.State.Order.Solution.SecondShipmentMain;
using OrderSideBySideMain = dev.kaldiroglu.State.Order.Solution.SideBySideMain;
using OrderTransitionTableMain = dev.kaldiroglu.State.Order.Solution.TransitionTableMain;
using GofMain = dev.kaldiroglu.State.Gof.Main;
using GofProblemMain = dev.kaldiroglu.State.Gof.Problem.Main;
using GofSolutionMain = dev.kaldiroglu.State.Gof.Solution.Main;
using DoorProblemMain = dev.kaldiroglu.State.Door.Problem.Main;
using DoorPattern1Main = dev.kaldiroglu.State.Door.Pattern1.Main;
using DoorPattern2Main = dev.kaldiroglu.State.Door.Pattern2.Main;
using PersonMain = dev.kaldiroglu.State.Person.Main;
using AirConditionerMain = dev.kaldiroglu.State.Hw.AirConditioner.Main;
using DocumentMain = dev.kaldiroglu.State.Hw.Document.Main;
using VendingMain = dev.kaldiroglu.State.Hw.Vending.Main;

namespace dev.kaldiroglu.State.Demo;

/// <summary>
/// Runs the State examples.
/// <para>
/// Each example runs on its own — <c>dotnet run -- gof</c> — and with no argument all of them
/// run in the order the course presents them.
/// </para>
/// </summary>
public static class Program
{
    private static readonly Dictionary<string, (string Group, Action Run)> Examples = new()
    {
        ["order-problem-stage-one"] = ("AN ONLINE ORDER", OrderProblemStageOneMain.Run),
        ["order-problem-stage-two"] = ("AN ONLINE ORDER", OrderProblemStageTwoMain.Run),
        ["order-problem-stage-three"] = ("AN ONLINE ORDER", OrderProblemStageThreeMain.Run),
        ["order-problem-second-shipment"] = ("AN ONLINE ORDER", OrderProblemSecondShipmentMain.Run),
        ["order-second-shipment"] = ("AN ONLINE ORDER", OrderSecondShipmentMain.Run),
        ["order-side-by-side"] = ("AN ONLINE ORDER", OrderSideBySideMain.Run),
        ["order-refused-request"] = ("AN ONLINE ORDER", OrderRefusedRequestMain.Run),
        ["order-transition-table"] = ("AN ONLINE ORDER", OrderTransitionTableMain.Run),
        ["gof-problem"] = ("GOF'S TCP CONNECTION", GofProblemMain.Run),
        ["gof-solution"] = ("GOF'S TCP CONNECTION", GofSolutionMain.Run),
        ["gof"] = ("GOF'S TCP CONNECTION", GofMain.Run),
        ["door-problem"] = ("A DOOR", DoorProblemMain.Run),
        ["door-pattern1"] = ("A DOOR", DoorPattern1Main.Run),
        ["door-pattern2"] = ("A DOOR", DoorPattern2Main.Run),
        ["person"] = ("A PERSON", PersonMain.Run),
        ["hw-airconditioner"] = ("HOMEWORK", AirConditionerMain.Run),
        ["hw-document"] = ("HOMEWORK", DocumentMain.Run),
        ["hw-vending"] = ("HOMEWORK", VendingMain.Run)
    };

    public static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            var name = args[0].ToLowerInvariant();
            if (!Examples.TryGetValue(name, out var example))
            {
                Console.WriteLine($"unknown example '{name}'. One of: {string.Join(", ", Examples.Keys)}");
                return;
            }

            example.Run();
            return;
        }

        string? lastGroup = null;
        foreach (var (name, (group, run)) in Examples)
        {
            if (group != lastGroup)
            {
                Heading(group);
                lastGroup = group;
            }

            Section(name);
            run();
        }
    }

    // ---------------------------------------------------------------- output

    private static void Heading(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }

    private static void Section(string title) =>
        Console.WriteLine($"\n--- {title} {new string('-', Math.Max(0, 68 - title.Length))}");
}
