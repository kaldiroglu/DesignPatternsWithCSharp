using System.Reflection;
using Xunit;

namespace dev.kaldiroglu.State.Tests.Order;

using dev.kaldiroglu.State.Order.Problem.EnumStates;
using dev.kaldiroglu.State.Order.Problem.Flags;
using dev.kaldiroglu.State.Order.Problem.Switching;

/// <summary>
/// The three designs of Part 1: flags, a switch, and status objects. Every figure the Part 1
/// slides quote about them is asserted here.
/// </summary>
public class ProblemTests
{
    private const string Source = "Order/Problem/";

    private const BindingFlags Declared =
        BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic;

    [Fact]
    public void FourFlagsSixteenCombinations()
    {
        var flags = typeof(FlagOrder).GetFields(Declared | BindingFlags.Instance)
            .Where(f => f.FieldType == typeof(bool))
            .ToList();

        Assert.Equal(4, flags.Count);
        Assert.Equal(16, 1 << flags.Count);
        // Only five of the combinations are real statuses.
        Assert.Equal(5, Enum.GetValues<Status>().Length);
    }

    [Fact]
    public void FlagsWork()
    {
        var order = new FlagOrder();
        order.Pay();
        order.Ship("TR-1");
        order.Deliver();

        Assert.Equal(["paid", "shipped TR-1", "delivered"], order.Events);
        Assert.Throws<InvalidOperationException>(order.Cancel);
    }

    [Fact]
    public void FlagsRefund()
    {
        var order = new FlagOrder();
        order.Pay();
        order.Cancel();

        Assert.Equal(["paid", "cancelled, refund issued"], order.Events);
        Assert.Throws<InvalidOperationException>(() => order.Ship("TR-1"));
    }

    [Fact]
    public void SwitchingOrder()
    {
        var order = new SwitchingOrder();
        Assert.Equal(Status.PLACED, order.Status);

        order.Pay();
        order.Ship("TR-1");
        Assert.Equal(Status.SHIPPED, order.Status);

        var refused = Assert.Throws<InvalidOperationException>(order.Cancel);
        Assert.Equal("cannot cancel a shipped order", refused.Message);

        order.Deliver();
        Assert.Equal(Status.DELIVERED, order.Status);
        Assert.Equal(["paid", "shipped TR-1", "delivered"], order.Events);
    }

    [Fact]
    public void SwitchesHaveNoDefault()
    {
        var code = Printed.CodeOf(Source + "Switching/SwitchingOrder.cs");

        // Pay, Ship, Deliver and Cancel each switch on the status, with a switch expression,
        // "status switch".
        Assert.Equal(4, Printed.CountOf(code, "status switch"));
        Assert.DoesNotContain("default", code);
    }

    [Fact]
    public void EnumFirstShipment()
    {
        var order = new EnumOrder();
        order.Pay();
        order.Ship("TR-1");
        order.FailDelivery();
        order.FailDelivery();
        Assert.Equal(OrderStatus.SHIPPED, order.Status);

        order.FailDelivery();

        Assert.Equal(OrderStatus.PAID, order.Status);
        Assert.Equal("back to the warehouse", order.Events[^1]);
    }

    [Fact]
    public void EnumSecondShipmentHasNoLimit()
    {
        var order = new EnumOrder();
        order.Pay();
        order.Ship("TR-1");
        order.FailDelivery();
        order.FailDelivery();
        order.FailDelivery();
        order.Ship("TR-2");
        order.FailDelivery();
        order.FailDelivery();
        order.FailDelivery();

        var events = order.Events.ToList();
        var secondShipment = events.Skip(events.IndexOf("shipped TR-2") + 1).ToList();
        Assert.Equal(["delivery attempt 4 failed", "delivery attempt 5 failed",
            "delivery attempt 6 failed"], secondShipment);
        // Still shipped: there is no limit.
        Assert.Equal(OrderStatus.SHIPPED, order.Status);

        // And it goes on: the check is == 3, so no later failure reaches it either.
        order.FailDelivery();
        Assert.Equal(OrderStatus.SHIPPED, order.Status);
    }

    [Fact]
    public void TheDataLivesInTheOrder()
    {
        // The order declares two internal properties.
        var orderMembers = typeof(EnumOrder).GetProperties(Declared | BindingFlags.Instance)
            .Select(p => p.Name)
            .ToList();
        Assert.Contains("TrackingNumber", orderMembers);
        Assert.Contains("FailedAttempts", orderMembers);

        // A C# enum cannot have methods, so OrderStatus is a class with five shared instances.
        Assert.False(typeof(OrderStatus).IsEnum);
        Assert.True(typeof(OrderStatus).IsAbstract);
        var constants = typeof(OrderStatus).GetFields(Declared | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(OrderStatus) && f.IsInitOnly)
            .ToList();
        Assert.Equal(5, constants.Count);

        // The status holds no data of its own. Its only instance field is the one behind Name.
        // Each constant's class declares none.
        var ownFields = typeof(OrderStatus).GetFields(Declared | BindingFlags.Instance)
            .Select(f => f.Name)
            .ToList();
        Assert.Equal(["<Name>k__BackingField"], ownFields);
        foreach (var constant in constants)
        {
            var type = constant.GetValue(null)!.GetType();
            Assert.Empty(type.GetFields(Declared | BindingFlags.Instance));
        }
    }

    /// <summary>One of EnumOrder's internal properties, read or written from the test assembly.</summary>
    private static PropertyInfo OrderProperty(string name) =>
        typeof(EnumOrder).GetProperty(name, BindingFlags.Instance | BindingFlags.NonPublic)!;

    /// <summary>Resetting FailedAttempts to 0 before the second shipment fixes the bug.</summary>
    [Fact]
    public void AResetFixesTheSecondShipment()
    {
        var order = new EnumOrder();
        order.Pay();
        order.Ship("TR-1");
        order.FailDelivery();
        order.FailDelivery();
        order.FailDelivery();
        OrderProperty("FailedAttempts").SetValue(order, 0);   // the line PAID.Ship does not have
        order.Ship("TR-2");
        order.FailDelivery();
        order.FailDelivery();
        order.FailDelivery();

        var events = order.Events.ToList();
        var secondShipment = events.Skip(events.IndexOf("shipped TR-2") + 1).ToList();
        Assert.Equal(["delivery attempt 1 failed", "delivery attempt 2 failed",
            "delivery attempt 3 failed", "back to the warehouse"], secondShipment);
        Assert.Equal(OrderStatus.PAID, order.Status);
    }

    /// <summary>Back at the warehouse the order is PAID, but it still holds the old tracking number.</summary>
    [Fact]
    public void TheTrackingNumberOutlivesTheShipment()
    {
        var order = new EnumOrder();
        order.Pay();
        order.Ship("TR-1");
        order.FailDelivery();
        order.FailDelivery();
        order.FailDelivery();

        Assert.Equal(OrderStatus.PAID, order.Status);
        Assert.Equal("TR-1", OrderProperty("TrackingNumber").GetValue(order));
        Assert.Equal(3, OrderProperty("FailedAttempts").GetValue(order));
    }

    [Fact]
    public void StageOneMainOutput()
    {
        Assert.Equal(["Stage one, four flags:   [paid, shipped TR-1, delivered]"],
            Printed.By(global::dev.kaldiroglu.State.Order.Problem.Flags.Main.Run));
    }

    [Fact]
    public void StageTwoMainOutput()
    {
        Assert.Equal(["Stage two, one switch:   cannot cancel a shipped order"],
            Printed.By(global::dev.kaldiroglu.State.Order.Problem.Switching.Main.Run));
    }

    [Fact]
    public void StageThreeMainOutput()
    {
        var lines = Printed.By(global::dev.kaldiroglu.State.Order.Problem.EnumStates.Main.Run);

        Assert.Equal([
            "Stage three, first shipment:  [paid, shipped TR-1, delivery attempt 1 failed, "
                + "delivery attempt 2 failed, delivery attempt 3 failed, back to the warehouse] -> PAID",
            "Stage three, second shipment: [shipped TR-2, delivery attempt 4 failed, "
                + "delivery attempt 5 failed, delivery attempt 6 failed, "
                + "delivery attempt 7 failed, delivery attempt 8 failed] -> SHIPPED",
            "The count was not reset, so it never equals 3 again: the courier has no limit."], lines);
    }

    [Fact]
    public void SecondShipmentMainOutput()
    {
        Assert.Equal(
            [
                "Stage three, second shipment: [shipped TR-2, delivery attempt 4 failed, "
                    + "delivery attempt 5 failed, delivery attempt 6 failed, "
                    + "delivery attempt 7 failed, delivery attempt 8 failed] -> SHIPPED",
                "The count was not reset, so it never equals 3 again: the courier has no limit."
            ],
            Printed.By(SecondShipmentMain.Run));
    }
}
